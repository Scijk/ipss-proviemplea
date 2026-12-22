using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Contracts;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;
using ProviEmplea.Web.Services;

namespace ProviEmplea.IntegrationTests;

public sealed class OracleApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseEnvironment("Development");

    public async Task<HttpClient> CreateAuthenticatedClientAsync(
        string roleName,
        CancellationToken cancellationToken)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        AuthenticatedUser user;
        if (roleName == "empresa")
        {
            user = await db.CompanyUsers
                .AsNoTracking()
                .Where(membership =>
                    membership.User.Role.Name == roleName &&
                    membership.User.ValidationStatus == "Aprobado" &&
                    membership.User.DeletedAt == null &&
                    membership.Company.DeletedAt == null &&
                    membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated)
                .OrderBy(membership => membership.User.CreatedAt)
                .Select(membership => new AuthenticatedUser(
                    membership.UserId,
                    membership.User.Email,
                    membership.User.RoleId,
                    membership.User.ValidationStatus,
                    membership.Company.MunicipalityStatus))
                .FirstAsync(cancellationToken);
        }
        else
        {
            user = await db.Users
                .AsNoTracking()
                .Where(candidate =>
                    candidate.Role.Name == roleName &&
                    candidate.ValidationStatus == "Aprobado" &&
                    candidate.DeletedAt == null)
                .OrderBy(candidate => candidate.CreatedAt)
                .Select(candidate => new AuthenticatedUser(
                    candidate.Id,
                    candidate.Email,
                    candidate.RoleId,
                    candidate.ValidationStatus))
                .FirstAsync(cancellationToken);
        }

        var token = await scope.ServiceProvider
            .GetRequiredService<AuthService>()
            .CreateTokenAsync(user, cancellationToken);
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var user = await db.Users
            .AsNoTracking()
            .Where(candidate => candidate.Id == userId && candidate.DeletedAt == null)
            .Select(candidate => new AuthenticatedUser(
                candidate.Id,
                candidate.Email,
                candidate.RoleId,
                candidate.ValidationStatus))
            .SingleAsync(cancellationToken);
        var token = await scope.ServiceProvider
            .GetRequiredService<AuthService>()
            .CreateTokenAsync(user, cancellationToken);
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}

public sealed class OracleIntegrationTests(OracleApplicationFactory factory)
    : IClassFixture<OracleApplicationFactory>
{
    [Fact]
    public async Task ReadyHealth_WithConfiguredOracle_ReturnsReady()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/health/ready",
            TestContext.Current.CancellationToken);
        var payload = await response.Content.ReadFromJsonAsync<HealthResponse>(
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ready", payload?.Status);
    }

    [Fact]
    public async Task Database_ContainsRequiredRolesAndCommunes()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var roles = await db.Roles
            .AsNoTracking()
            .Select(role => role.Name)
            .ToListAsync(TestContext.Current.CancellationToken);
        var communeCount = await db.Communes
            .AsNoTracking()
            .CountAsync(TestContext.Current.CancellationToken);

        Assert.True(await db.Database.CanConnectAsync(TestContext.Current.CancellationToken));
        Assert.Contains("admin", roles);
        Assert.Contains("asesor", roles);
        Assert.Contains("talento", roles);
        Assert.Contains("empresa", roles);
        Assert.Equal(346, communeCount);
    }

    [Fact]
    public async Task Database_PreservesSpanishCatalogText()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var cancellationToken = TestContext.Current.CancellationToken;
        var communeNames = await db.Communes
            .AsNoTracking()
            .Where(commune => commune.Name == "Ñuñoa" || commune.Name == "Peñalolén")
            .Select(commune => commune.Name)
            .ToListAsync(cancellationToken);
        var spanishLanguageExists = await db.Languages
            .AsNoTracking()
            .AnyAsync(language => language.Name == "Español", cancellationToken);

        Assert.Contains("Ñuñoa", communeNames);
        Assert.Contains("Peñalolén", communeNames);
        Assert.True(spanishLanguageExists, "El catálogo debe conservar el nombre Español.");
    }

    [Fact]
    public async Task Database_ContainsLocalCompanyMembershipFixtures()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var cancellationToken = TestContext.Current.CancellationToken;
        var companyUserCount = await db.Users
            .AsNoTracking()
            .CountAsync(
                user => user.Role.Name == "empresa" && user.DeletedAt == null,
                cancellationToken);
        var membershipCount = await db.CompanyUsers
            .AsNoTracking()
            .CountAsync(cancellationToken);
        var validatedMembershipCount = await db.CompanyUsers
            .AsNoTracking()
            .CountAsync(
                membership =>
                    membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated &&
                    membership.Company.DeletedAt == null &&
                    membership.User.DeletedAt == null,
                cancellationToken);
        var eligibleMembershipCount = await db.CompanyUsers
            .AsNoTracking()
            .CountAsync(
                membership =>
                    membership.User.Role.Name == "empresa" &&
                    membership.User.ValidationStatus == "Aprobado" &&
                    membership.User.DeletedAt == null &&
                    membership.Company.DeletedAt == null &&
                    membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated,
                cancellationToken);
        var membershipStates = await db.CompanyUsers
            .AsNoTracking()
            .OrderBy(membership => membership.Company.MunicipalityStatus)
            .Select(membership => new
            {
                Role = membership.User.Role.Name,
                UserStatus = membership.User.ValidationStatus,
                CompanyStatus = membership.Company.MunicipalityStatus,
                UserDeleted = membership.User.DeletedAt != null,
                CompanyDeleted = membership.Company.DeletedAt != null
            })
            .ToListAsync(cancellationToken);
        var stateSummary = string.Join(
            "; ",
            membershipStates.Select(state =>
                $"rol={state.Role}, usuario={state.UserStatus}, empresa={state.CompanyStatus}, usuarioEliminado={state.UserDeleted}, empresaEliminada={state.CompanyDeleted}"));

        Assert.True(
            eligibleMembershipCount > 0,
            $"Fixtures empresa incompletos: usuarios={companyUserCount}, membresías={membershipCount}, membresías validadas={validatedMembershipCount}, elegibles={eligibleMembershipCount}. Estados: {stateSummary}");
    }

    [Fact]
    public async Task MunicipalServices_ReadSeededQueuesAndStaff()
    {
        using var scope = factory.Services.CreateScope();
        var talentService = scope.ServiceProvider.GetRequiredService<TalentProfileService>();
        var companyService = scope.ServiceProvider.GetRequiredService<CompanyService>();
        var recruitmentService = scope.ServiceProvider.GetRequiredService<RecruitmentService>();
        var adminUserService = scope.ServiceProvider.GetRequiredService<AdminUserService>();
        var cancellationToken = TestContext.Current.CancellationToken;

        var talents = await talentService.GetPendingReviewsAsync(cancellationToken);
        var companies = await companyService.GetPendingReviewsAsync(cancellationToken);
        var requests = await recruitmentService.GetAllRequestsAsync(cancellationToken);
        var staff = await adminUserService.GetStaffAsync(cancellationToken);

        Assert.NotEmpty(talents);
        Assert.NotEmpty(companies);
        Assert.NotEmpty(requests);
        Assert.Contains(staff, member => member.Role == "admin");
        Assert.Contains(staff, member => member.Role == "asesor");
    }

    [Fact]
    public async Task ReviewAssignment_AllowsOnlyOneConcurrentOwner()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        Guid talentUserId;
        List<Guid> staffUserIds;
        List<Guid> existingHistoryIds;
        int existingAssignmentCount;

        using (var setupScope = factory.Services.CreateScope())
        {
            var db = setupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            talentUserId = await db.Users
                .AsNoTracking()
                .Where(user =>
                    user.RoleId == 2 &&
                    user.ValidationStatus == "Pendiente" &&
                    user.DeletedAt == null &&
                    user.AssignedStaffUserId == null)
                .Select(user => user.Id)
                .FirstAsync(cancellationToken);
            staffUserIds = await db.Users
                .AsNoTracking()
                .Where(user =>
                    (user.RoleId == 1 || user.RoleId == 4) &&
                    user.DeletedAt == null &&
                    (user.StaffProfile == null || user.StaffProfile.Active))
                .OrderBy(user => user.RoleId)
                .Select(user => user.Id)
                .Take(2)
                .ToListAsync(cancellationToken);
            existingHistoryIds = await db.ReviewAssignmentHistory
                .AsNoTracking()
                .Where(item => item.TalentUserId == talentUserId)
                .Select(item => item.Id)
                .ToListAsync(cancellationToken);
            existingAssignmentCount = await db.ReviewAssignmentHistory
                .AsNoTracking()
                .CountAsync(
                    item =>
                        item.TalentUserId == talentUserId &&
                        item.Action == "Tomado",
                    cancellationToken);
        }

        Assert.Equal(2, staffUserIds.Count);

        try
        {
            using var firstScope = factory.Services.CreateScope();
            using var secondScope = factory.Services.CreateScope();
            var firstService = firstScope.ServiceProvider
                .GetRequiredService<ReviewCaseAssignmentService>();
            var secondService = secondScope.ServiceProvider
                .GetRequiredService<ReviewCaseAssignmentService>();

            var results = await Task.WhenAll(
                firstService.TakeTalentAsync(talentUserId, staffUserIds[0], cancellationToken),
                secondService.TakeTalentAsync(talentUserId, staffUserIds[1], cancellationToken));

            Assert.Single(results, result => result.Succeeded);

            using var verificationScope = factory.Services.CreateScope();
            var verificationDb = verificationScope.ServiceProvider
                .GetRequiredService<ProviEmpleaDbContext>();
            var assignedStaffUserId = await verificationDb.Users
                .AsNoTracking()
                .Where(user => user.Id == talentUserId)
                .Select(user => user.AssignedStaffUserId)
                .SingleAsync(cancellationToken);
            var assignmentCount = await verificationDb.ReviewAssignmentHistory
                .AsNoTracking()
                .CountAsync(
                    item =>
                        item.TalentUserId == talentUserId &&
                        item.Action == "Tomado",
                    cancellationToken);

            Assert.True(
                assignedStaffUserId.HasValue &&
                staffUserIds.Contains(assignedStaffUserId.Value));
            Assert.Equal(existingAssignmentCount + 1, assignmentCount);
        }
        finally
        {
            using var cleanupScope = factory.Services.CreateScope();
            var cleanupDb = cleanupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var talent = await cleanupDb.Users.SingleAsync(
                user => user.Id == talentUserId,
                CancellationToken.None);
            talent.AssignedStaffUserId = null;
            talent.AssignedAt = null;
            var currentHistory = await cleanupDb.ReviewAssignmentHistory
                .Where(item => item.TalentUserId == talentUserId)
                .ToListAsync(CancellationToken.None);
            cleanupDb.ReviewAssignmentHistory.RemoveRange(
                currentHistory.Where(item => !existingHistoryIds.Contains(item.Id)));
            await cleanupDb.SaveChangesAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task RoleAuthorization_SeparatesAdminAndAdvisorPermissions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var admin = await factory.CreateAuthenticatedClientAsync("admin", cancellationToken);
        using var advisor = await factory.CreateAuthenticatedClientAsync("asesor", cancellationToken);

        using var adminUsers = await admin.GetAsync(
            "/api/v1/admin/usuarios?page=1&limit=10",
            cancellationToken);
        using var advisorUsers = await advisor.GetAsync(
            "/api/v1/admin/usuarios?page=1&limit=10",
            cancellationToken);
        using var adminTalents = await admin.GetAsync(
            "/api/v1/admin/talentos/pendientes",
            cancellationToken);
        using var advisorTalents = await advisor.GetAsync(
            "/api/v1/admin/talentos/pendientes",
            cancellationToken);
        using var advisorRequests = await advisor.GetAsync(
            "/api/v1/admin/solicitudes",
            cancellationToken);

        Assert.Equal(HttpStatusCode.OK, adminUsers.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, advisorUsers.StatusCode);
        Assert.Equal(HttpStatusCode.OK, adminTalents.StatusCode);
        Assert.Equal(HttpStatusCode.OK, advisorTalents.StatusCode);
        Assert.Equal(HttpStatusCode.OK, advisorRequests.StatusCode);
    }

    [Fact]
    public async Task TalentResources_AreScopedToAuthenticatedOwner()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var ownedExperience = await db.WorkExperiences
            .AsNoTracking()
            .Where(item => item.DeletedAt == null && item.TalentProfile.DeletedAt == null)
            .Select(item => new
            {
                item.Id,
                OwnerId = item.TalentProfile.UserId,
                item.EmployerName,
                item.JobTitle,
                item.Description,
                item.StartDate,
                item.EndDate
            })
            .FirstAsync(cancellationToken);
        var otherTalent = await db.TalentProfiles
            .AsNoTracking()
            .Where(item =>
                item.UserId != ownedExperience.OwnerId &&
                item.DeletedAt == null &&
                item.User.DeletedAt == null)
            .Select(item => new { item.UserId, item.User.Email })
            .FirstAsync(cancellationToken);
        using var otherClient = await factory.CreateAuthenticatedClientAsync(
            otherTalent.UserId,
            cancellationToken);

        using var profileResponse = await otherClient.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);
        using var experiencesResponse = await otherClient.GetAsync(
            "/api/v1/talento/experiencia",
            cancellationToken);
        using var updateResponse = await otherClient.PutAsJsonAsync(
            $"/api/v1/talento/experiencia/{ownedExperience.Id}",
            new SaveWorkExperienceRequest
            {
                Empresa = "Intento QA aislado",
                Cargo = "No autorizado",
                FechaInicio = DateTime.UtcNow.Date
            },
            cancellationToken);
        using var deleteResponse = await otherClient.DeleteAsync(
            $"/api/v1/talento/experiencia/{ownedExperience.Id}",
            cancellationToken);
        var profile = await profileResponse.Content
            .ReadFromJsonAsync<ApiResponse<TalentProfileResponse>>(cancellationToken);
        var experiences = await experiencesResponse.Content
            .ReadFromJsonAsync<ApiResponse<List<WorkExperienceResponse>>>(cancellationToken);

        Assert.Equal(HttpStatusCode.OK, profileResponse.StatusCode);
        Assert.True(profile?.Data?.Correo == otherTalent.Email);
        Assert.Equal(HttpStatusCode.OK, experiencesResponse.StatusCode);
        Assert.DoesNotContain(experiences?.Data ?? [], item => item.Id == ownedExperience.Id);
        Assert.Equal(HttpStatusCode.NotFound, updateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);

        var unchanged = await db.WorkExperiences
            .AsNoTracking()
            .Where(item => item.Id == ownedExperience.Id)
            .Select(item => new
            {
                item.EmployerName,
                item.JobTitle,
                item.Description,
                item.StartDate,
                item.EndDate,
                item.DeletedAt
            })
            .SingleAsync(cancellationToken);
        Assert.True(
            unchanged.EmployerName == ownedExperience.EmployerName &&
            unchanged.JobTitle == ownedExperience.JobTitle &&
            unchanged.Description == ownedExperience.Description &&
            unchanged.StartDate == ownedExperience.StartDate &&
            unchanged.EndDate == ownedExperience.EndDate &&
            unchanged.DeletedAt is null);
    }

    [Fact]
    public async Task TalentDocuments_ValidateContentPersistPrivatelyAndEnforceOwnership()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var storageRoot = Path.Combine(
            Path.GetTempPath(),
            $"proviemplea-qa-{Guid.NewGuid():N}");
        Guid uploadedDocumentId = Guid.Empty;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var originalStorageRoot = configuration["FileStorage:RootPath"];
            configuration["FileStorage:RootPath"] = storageRoot;
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var talentIds = await db.TalentProfiles
                    .AsNoTracking()
                    .Where(item => item.DeletedAt == null && item.User.DeletedAt == null)
                    .OrderBy(item => item.CreatedAt)
                    .Select(item => item.UserId)
                    .Take(2)
                    .ToListAsync(cancellationToken);
                Assert.Equal(2, talentIds.Count);
                var ownerId = talentIds[0];
                var otherTalentId = talentIds[1];
                var service = scope.ServiceProvider.GetRequiredService<TalentDocumentService>();

                var invalidExtension = await service.UploadProofOfResidenceAsync(
                    ownerId,
                    CreateFormFile("contenido"u8.ToArray(), "archivo.exe", "application/octet-stream"),
                    cancellationToken);
                var invalidMime = await service.UploadProofOfResidenceAsync(
                    ownerId,
                    CreateFormFile("%PDF-prueba"u8.ToArray(), "archivo.pdf", "image/png"),
                    cancellationToken);
                var invalidSignature = await service.UploadProofOfResidenceAsync(
                    ownerId,
                    CreateFormFile("contenido"u8.ToArray(), "archivo.pdf", "application/pdf"),
                    cancellationToken);
                var oversizedFile = new FormFile(
                    Stream.Null,
                    0,
                    TalentDocumentService.MaximumFileSize + 1,
                    "archivo",
                    "archivo.pdf")
                {
                    Headers = new HeaderDictionary(),
                    ContentType = "application/pdf"
                };
                var oversized = await service.UploadProofOfResidenceAsync(
                    ownerId,
                    oversizedFile,
                    cancellationToken);
                var validBytes = "%PDF-prueba-qa"u8.ToArray();
                var uploaded = await service.UploadProofOfResidenceAsync(
                    ownerId,
                    CreateFormFile(validBytes, "certificado.pdf", "application/pdf"),
                    cancellationToken);

                Assert.Equal("Formato no permitido. Usa PDF, Word, JPG o PNG.", invalidExtension.Error);
                Assert.Equal("El tipo de contenido no coincide con la extensión del archivo.", invalidMime.Error);
                Assert.Equal("El contenido del archivo no corresponde al formato declarado.", invalidSignature.Error);
                Assert.Equal("El archivo supera el límite de 5 MB.", oversized.Error);
                Assert.Null(uploaded.Error);
                Assert.NotNull(uploaded.Document);
                uploadedDocumentId = uploaded.Document.Id;

                var owned = await service.GetOwnedProofDocumentAsync(
                    ownerId,
                    uploadedDocumentId,
                    cancellationToken);
                var denied = await service.GetOwnedProofDocumentAsync(
                    otherTalentId,
                    uploadedDocumentId,
                    cancellationToken);

                Assert.NotNull(owned?.FullPath);
                Assert.StartsWith(
                    Path.GetFullPath(storageRoot) + Path.DirectorySeparatorChar,
                    owned.FullPath,
                    StringComparison.OrdinalIgnoreCase);
                Assert.Equal(validBytes, await File.ReadAllBytesAsync(owned.FullPath, cancellationToken));
                Assert.Null(denied);
            }
            finally
            {
                await transaction.RollbackAsync(cancellationToken);
                configuration["FileStorage:RootPath"] = originalStorageRoot;
                if (Directory.Exists(storageRoot))
                {
                    Directory.Delete(storageRoot, recursive: true);
                }
            }
        }

        await using var verificationScope = factory.Services.CreateAsyncScope();
        var verificationDb = verificationScope.ServiceProvider
            .GetRequiredService<ProviEmpleaDbContext>();
        Assert.False(await verificationDb.TalentDocuments
            .AsNoTracking()
            .AnyAsync(item => item.Id == uploadedDocumentId, cancellationToken));
        Assert.False(Directory.Exists(storageRoot));
    }

    [Fact]
    public async Task TalentProfileAndExperience_ValidateDuplicatesDatesAndRollbackWrites()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        Guid targetUserId = Guid.Empty;
        Guid createdExperienceId = Guid.Empty;
        string originalName = string.Empty;
        string originalRut = string.Empty;
        string originalPhone = string.Empty;
        string? originalSummary = null;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var profiles = await db.TalentProfiles
                .AsNoTracking()
                .Where(item => item.DeletedAt == null && item.User.DeletedAt == null)
                .OrderBy(item => item.CreatedAt)
                .Select(item => new
                {
                    item.UserId,
                    item.FullName,
                    item.NationalId,
                    item.Phone,
                    item.Summary
                })
                .Take(2)
                .ToListAsync(cancellationToken);
            Assert.Equal(2, profiles.Count);
            var target = profiles[0];
            var other = profiles[1];
            targetUserId = target.UserId;
            originalName = target.FullName;
            originalRut = target.NationalId;
            originalPhone = target.Phone;
            originalSummary = target.Summary;

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var service = scope.ServiceProvider.GetRequiredService<TalentProfileService>();
                var saved = await service.SaveProfileAsync(
                    target.UserId,
                    new SaveTalentProfileRequest
                    {
                        NombreCompleto = "Perfil QA temporal",
                        Rut = "7000013K",
                        Telefono = "+56911111111",
                        Resumen = "Cambio aislado con rollback."
                    },
                    cancellationToken);
                var duplicateRut = await service.SaveProfileAsync(
                    target.UserId,
                    new SaveTalentProfileRequest
                    {
                        NombreCompleto = "Perfil QA duplicado",
                        Rut = other.NationalId,
                        Telefono = "+56911111111"
                    },
                    cancellationToken);
                var invalidDates = await service.AddWorkExperienceAsync(
                    target.UserId,
                    new SaveWorkExperienceRequest
                    {
                        Empresa = "Organización QA",
                        Cargo = "Analista",
                        FechaInicio = new DateTime(2026, 2, 1),
                        FechaFin = new DateTime(2026, 1, 1)
                    },
                    cancellationToken);
                var created = await service.AddWorkExperienceAsync(
                    target.UserId,
                    new SaveWorkExperienceRequest
                    {
                        Empresa = "Organización QA",
                        Cargo = "Analista",
                        FechaInicio = new DateTime(2025, 1, 1),
                        FechaFin = new DateTime(2025, 12, 31)
                    },
                    cancellationToken);

                Assert.Null(saved.Error);
                Assert.Equal("El RUT ya está asociado a otro perfil.", duplicateRut.Error);
                Assert.Equal(
                    "La fecha de término no puede ser anterior a la fecha de inicio.",
                    invalidDates.Error);
                Assert.Null(created.Error);
                Assert.NotNull(created.Experience);
                createdExperienceId = created.Experience.Id;
            }
            finally
            {
                await transaction.RollbackAsync(cancellationToken);
            }
        }

        await using var verificationScope = factory.Services.CreateAsyncScope();
        var verificationDb = verificationScope.ServiceProvider
            .GetRequiredService<ProviEmpleaDbContext>();
        var restored = await verificationDb.TalentProfiles
            .AsNoTracking()
            .Where(item => item.UserId == targetUserId)
            .Select(item => new
            {
                item.FullName,
                item.NationalId,
                item.Phone,
                item.Summary
            })
            .SingleAsync(cancellationToken);
        Assert.True(
            restored.FullName == originalName &&
            restored.NationalId == originalRut &&
            restored.Phone == originalPhone &&
            restored.Summary == originalSummary);
        Assert.False(await verificationDb.WorkExperiences
            .AsNoTracking()
            .AnyAsync(item => item.Id == createdExperienceId, cancellationToken));
    }

    [Fact]
    public async Task RegistrationAndPendingCompany_EnforceValidationAndAccessRestrictions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var talentEmail = await db.Users
            .AsNoTracking()
            .Where(user => user.Role.Name == "talento" && user.DeletedAt == null)
            .Select(user => user.Email)
            .FirstAsync(cancellationToken);
        var pendingCompany = await db.CompanyUsers
            .AsNoTracking()
            .Where(item =>
                item.User.Role.Name == "empresa" &&
                item.User.DeletedAt == null &&
                item.Company.DeletedAt == null &&
                item.Company.MunicipalityStatus == CompanyValidationStatus.Pending)
            .Select(item => new
            {
                item.UserId,
                item.User.Email,
                item.Company.TaxId,
                item.Company.Name,
                item.Company.IndustryId,
                item.Company.CompanyTypeId,
                item.Company.CommuneId
            })
            .FirstAsync(cancellationToken);
        using var anonymous = factory.CreateClient();

        using var invalidTalent = await anonymous.PostAsJsonAsync(
            "/api/v1/auth/register/talento",
            new RegisterTalentRequest
            {
                Correo = "correo-invalido",
                Password = "corta"
            },
            cancellationToken);
        using var duplicateTalent = await anonymous.PostAsJsonAsync(
            "/api/v1/auth/register/talento",
            new RegisterTalentRequest
            {
                Correo = talentEmail,
                Password = "QaTemporal2026!"
            },
            cancellationToken);
        using var duplicateCompany = await anonymous.PostAsJsonAsync(
            "/api/v1/auth/register/empresa",
            new RegisterCompanyRequest
            {
                Correo = pendingCompany.Email,
                Password = "QaTemporal2026!",
                RutEmpresa = "123456785",
                NombreEmpresa = pendingCompany.Name,
                IdRubro = pendingCompany.IndustryId,
                IdTipoEmpresa = pendingCompany.CompanyTypeId,
                NombresContacto = "Contacto",
                ApellidosContacto = "Ficticio",
                CargoContacto = "Representante",
                TelefonoContacto = "+56911111111",
                Direccion = "Dirección ficticia 123",
                IdComuna = pendingCompany.CommuneId ?? 1,
                TelefonoEmpresa = "+56221111111",
                AceptaTerminos = true
            },
            cancellationToken);
        using var pendingCompanyClient = await factory.CreateAuthenticatedClientAsync(
            pendingCompany.UserId,
            cancellationToken);
        using var pendingProfile = await pendingCompanyClient.GetAsync(
            "/api/v1/empresa/perfil",
            cancellationToken);
        using var pendingShowcase = await pendingCompanyClient.GetAsync(
            "/api/v1/empresa/vitrina",
            cancellationToken);
        using var pendingRequests = await pendingCompanyClient.GetAsync(
            "/api/v1/empresa/solicitudes",
            cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, invalidTalent.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicateTalent.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicateCompany.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, pendingProfile.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, pendingShowcase.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, pendingRequests.StatusCode);
    }

    [Fact]
    public async Task LocalRegistrationFixtures_UseValidNationalIds()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var talentIds = await db.TalentProfiles
            .AsNoTracking()
            .Where(item => item.DeletedAt == null)
            .Select(item => item.NationalId)
            .ToListAsync(cancellationToken);
        var companyIds = await db.Companies
            .AsNoTracking()
            .Where(item => item.DeletedAt == null)
            .Select(item => item.TaxId)
            .ToListAsync(cancellationToken);
        var invalidTalentCount = talentIds.Count(
            value => ChileanNationalId.NormalizeAndValidate(value) is null);
        var invalidCompanyCount = companyIds.Count(
            value => ChileanNationalId.NormalizeAndValidate(value) is null);

        Assert.True(
            invalidTalentCount == 0 && invalidCompanyCount == 0,
            $"Fixtures con RUT inválido: talento={invalidTalentCount}, empresa={invalidCompanyCount}.");
    }

    [Fact]
    public async Task Authentication_ReturnsSameGenericErrorForInvalidCredentials()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var existingEmail = await db.Users
            .AsNoTracking()
            .Where(user => user.DeletedAt == null)
            .Select(user => user.Email)
            .FirstAsync(cancellationToken);
        using var client = factory.CreateClient();

        using var existingResponse = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest
            {
                Correo = existingEmail,
                Password = "QaIncorrecta2026!"
            },
            cancellationToken);
        using var unknownResponse = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest
            {
                Correo = $"qa-inexistente-{Guid.NewGuid():N}@example.invalid",
                Password = "QaIncorrecta2026!"
            },
            cancellationToken);
        var existingError = await existingResponse.Content
            .ReadFromJsonAsync<ApiResponse<object>>(cancellationToken);
        var unknownError = await unknownResponse.Content
            .ReadFromJsonAsync<ApiResponse<object>>(cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, existingResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownResponse.StatusCode);
        Assert.Equal(existingError?.Message, unknownError?.Message);
        Assert.Equal("Correo o contraseña incorrectos", existingError?.Message);
    }

    [Fact]
    public async Task Jwt_ValidatesClaimsSignatureIssuerAudienceAndLifetime()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var user = await db.Users
            .AsNoTracking()
            .Where(candidate =>
                candidate.Role.Name == "talento" &&
                candidate.ValidationStatus == "Aprobado" &&
                candidate.DeletedAt == null)
            .Select(candidate => new AuthenticatedUser(
                candidate.Id,
                candidate.Email,
                candidate.RoleId,
                candidate.ValidationStatus))
            .FirstAsync(cancellationToken);
        var settings = scope.ServiceProvider
            .GetRequiredService<IOptions<JwtSettings>>()
            .Value;
        var validToken = await scope.ServiceProvider
            .GetRequiredService<AuthService>()
            .CreateTokenAsync(user, cancellationToken);
        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(validToken);
        var parts = validToken.Split('.');
        parts[2] = (parts[2][0] == 'A' ? 'B' : 'A') + parts[2][1..];
        var tamperedToken = string.Join('.', parts);
        var now = DateTime.UtcNow;
        var expiredToken = CreateTestToken(
            settings,
            user,
            "talento",
            now.AddMinutes(-10),
            now.AddMinutes(-2));
        var wrongIssuerToken = CreateTestToken(
            settings,
            user,
            "talento",
            now.AddMinutes(-1),
            now.AddMinutes(5),
            issuer: settings.Issuer + ".otro");
        var wrongAudienceToken = CreateTestToken(
            settings,
            user,
            "talento",
            now.AddMinutes(-1),
            now.AddMinutes(5),
            audience: settings.Audience + ".otra");
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", validToken);
        using var validResponse = await client.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tamperedToken);
        using var tamperedResponse = await client.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", expiredToken);
        using var expiredResponse = await client.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", wrongIssuerToken);
        using var wrongIssuerResponse = await client.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", wrongAudienceToken);
        using var wrongAudienceResponse = await client.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);

        Assert.Equal(SecurityAlgorithms.HmacSha256, parsed.Header.Alg);
        Assert.Contains(parsed.Claims, claim =>
            claim.Type == JwtRegisteredClaimNames.Sub &&
            claim.Value == user.IdUsuario.ToString());
        Assert.Contains(parsed.Claims, claim =>
            claim.Type == ClaimTypes.Role &&
            claim.Value == "talento");
        Assert.True(parsed.ValidTo > DateTime.UtcNow);
        Assert.Equal(HttpStatusCode.OK, validResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, tamperedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, expiredResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongIssuerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongAudienceResponse.StatusCode);
    }

    [Fact]
    public async Task CookieSession_RequiresAntiforgeryForUnsafeRequests()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var user = await db.Users
            .AsNoTracking()
            .Where(candidate =>
                candidate.Role.Name == "talento" &&
                candidate.ValidationStatus == "Aprobado" &&
                candidate.DeletedAt == null)
            .Select(candidate => new AuthenticatedUser(
                candidate.Id,
                candidate.Email,
                candidate.RoleId,
                candidate.ValidationStatus))
            .FirstAsync(cancellationToken);
        var token = await scope.ServiceProvider
            .GetRequiredService<AuthService>()
            .CreateTokenAsync(user, cancellationToken);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });
        var authCookie = $"{AuthCookie.Name}={token}";

        using var cookieGetRequest = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/v1/talento/perfil");
        cookieGetRequest.Headers.Add("Cookie", authCookie);
        using var cookieGetResponse = await client.SendAsync(
            cookieGetRequest,
            cancellationToken);

        using var cookiePostRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/talento/experiencia");
        cookiePostRequest.Headers.Add("Cookie", authCookie);
        cookiePostRequest.Content = JsonContent.Create(new SaveWorkExperienceRequest
        {
            Empresa = "Organización QA",
            Cargo = "Analista",
            FechaInicio = new DateTime(2026, 2, 1),
            FechaFin = new DateTime(2026, 1, 1)
        });
        using var cookiePostResponse = await client.SendAsync(
            cookiePostRequest,
            cancellationToken);
        var antiforgeryError = await cookiePostResponse.Content
            .ReadFromJsonAsync<ApiResponse<object>>(cancellationToken);

        using var bearerPostRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/talento/experiencia");
        bearerPostRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        bearerPostRequest.Content = JsonContent.Create(new SaveWorkExperienceRequest
        {
            Empresa = "Organización QA",
            Cargo = "Analista",
            FechaInicio = new DateTime(2026, 2, 1),
            FechaFin = new DateTime(2026, 1, 1)
        });
        using var bearerPostResponse = await client.SendAsync(
            bearerPostRequest,
            cancellationToken);
        var applicationError = await bearerPostResponse.Content
            .ReadFromJsonAsync<ApiResponse<object>>(cancellationToken);

        using var razorGetRequest = new HttpRequestMessage(
            HttpMethod.Get,
            "/talento/perfil");
        razorGetRequest.Headers.Add("Cookie", authCookie);
        using var razorGetResponse = await client.SendAsync(
            razorGetRequest,
            cancellationToken);
        var html = await razorGetResponse.Content.ReadAsStringAsync(cancellationToken);
        var antiforgeryCookie = razorGetResponse.Headers
            .GetValues("Set-Cookie")
            .Select(value => value.Split(';', 2)[0])
            .Single(value => value.StartsWith(
                "ProviEmplea.Antiforgery=",
                StringComparison.Ordinal));
        var formTokenMatch = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"",
            RegexOptions.CultureInvariant);
        Assert.True(formTokenMatch.Success);

        using var validAntiforgeryRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/talento/perfil");
        validAntiforgeryRequest.Headers.Add(
            "Cookie",
            $"{authCookie}; {antiforgeryCookie}");
        validAntiforgeryRequest.Content = new FormUrlEncodedContent(
        [
            new("__RequestVerificationToken", formTokenMatch.Groups[1].Value),
            new("Input.NombreCompleto", string.Empty),
            new("Input.Rut", string.Empty),
            new("Input.Telefono", string.Empty)
        ]);
        using var validAntiforgeryResponse = await client.SendAsync(
            validAntiforgeryRequest,
            cancellationToken);

        Assert.Equal(HttpStatusCode.OK, cookieGetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, cookiePostResponse.StatusCode);
        Assert.Equal(
            "La solicitud no superó la validación antifalsificación.",
            antiforgeryError?.Message);
        Assert.Equal(HttpStatusCode.BadRequest, bearerPostResponse.StatusCode);
        Assert.Equal(
            "La fecha de término no puede ser anterior a la fecha de inicio.",
            applicationError?.Message);
        Assert.Equal(HttpStatusCode.OK, razorGetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, validAntiforgeryResponse.StatusCode);
    }

    [Fact]
    public async Task BlindTalentProfiles_ExposeOnlyAllowlistedInformation()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var companyUserId = await db.CompanyUsers
            .AsNoTracking()
            .Where(membership =>
                membership.User.ValidationStatus == "Aprobado" &&
                membership.User.DeletedAt == null &&
                membership.Company.DeletedAt == null &&
                membership.Company.MunicipalityStatus == CompanyValidationStatus.Validated)
            .Select(membership => membership.UserId)
            .FirstAsync(cancellationToken);
        var service = scope.ServiceProvider.GetRequiredService<RecruitmentService>();

        var profiles = await service.GetBlindProfilesAsync(
            companyUserId,
            null,
            null,
            null,
            null,
            cancellationToken);

        Assert.NotEmpty(profiles);
        Assert.All(profiles, profile => Assert.NotEmpty(profile.Experiencia));
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(profiles));
        foreach (var serializedProfile in document.RootElement.EnumerateArray())
        {
            Assert.Equal(
                [
                    "competencias",
                    "educacion",
                    "experiencia",
                    "id_talento",
                    "idiomas",
                    "jornada_deseada",
                    "modalidad_deseada",
                    "perfeccionamiento",
                    "solicitud_activa"
                ],
                serializedProfile.EnumerateObject()
                    .Select(property => property.Name)
                    .Order()
                    .ToArray());
            foreach (var education in serializedProfile.GetProperty("educacion").EnumerateArray())
            {
                Assert.Equal(
                    ["carrera", "fecha_terminacion", "institucion", "nivel_educacional"],
                    education.EnumerateObject().Select(property => property.Name).Order().ToArray());
            }
            foreach (var training in serializedProfile.GetProperty("perfeccionamiento").EnumerateArray())
            {
                Assert.Equal(
                    ["anio_certificacion", "institucion", "nombre_curso"],
                    training.EnumerateObject().Select(property => property.Name).Order().ToArray());
            }
            foreach (var experience in serializedProfile.GetProperty("experiencia").EnumerateArray())
            {
                Assert.Equal(
                    ["cargo", "fecha_fin", "fecha_inicio", "lugar_trabajo"],
                    experience.EnumerateObject().Select(property => property.Name).Order().ToArray());
            }
            foreach (var competency in serializedProfile.GetProperty("competencias").EnumerateArray())
            {
                Assert.Equal(
                    ["id", "nombre"],
                    competency.EnumerateObject().Select(property => property.Name).Order().ToArray());
            }
            foreach (var language in serializedProfile.GetProperty("idiomas").EnumerateArray())
            {
                Assert.Equal(
                    ["id_idioma", "nivel", "nombre"],
                    language.EnumerateObject().Select(property => property.Name).Order().ToArray());
            }
        }
    }

    [Fact]
    public async Task RecruitmentRequests_EnforceTransitionsAndHideInternalNotes()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        Guid requestId;
        int originalStatusId;
        string? originalNotes;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var request = await db.RecruitmentRequests
                .Include(item => item.Status)
                .FirstAsync(cancellationToken);
            var requestedStatus = await db.RecruitmentStatuses
                .SingleAsync(status => status.Name == "Solicitado", cancellationToken);
            var actorUserId = await db.Users
                .Where(user =>
                    (user.Role.Name == "admin" || user.Role.Name == "asesor") &&
                    user.ValidationStatus == "Aprobado" &&
                    user.DeletedAt == null)
                .Select(user => user.Id)
                .FirstAsync(cancellationToken);
            requestId = request.Id;
            originalStatusId = request.StatusId;
            originalNotes = request.InternalNotes;
            request.StatusId = requestedStatus.Id;
            request.InternalNotes = null;
            await db.SaveChangesAsync(cancellationToken);
            db.ChangeTracker.Clear();

            var service = scope.ServiceProvider.GetRequiredService<RecruitmentService>();
            var invalidTransition = await service.UpdateRequestAsync(
                requestId,
                "Seleccionado",
                "No debe persistir",
                actorUserId,
                cancellationToken);
            var validTransition = await service.UpdateRequestAsync(
                requestId,
                "Contactado",
                "  Seguimiento reservado QA  ",
                actorUserId,
                cancellationToken);
            var updated = await db.RecruitmentRequests
                .AsNoTracking()
                .SingleAsync(item => item.Id == requestId, cancellationToken);
            var companyUserId = await db.CompanyUsers
                .Where(membership => membership.CompanyId == updated.CompanyId)
                .Select(membership => membership.UserId)
                .FirstAsync(cancellationToken);
            var talentUserId = await db.TalentProfiles
                .Where(profile => profile.Id == updated.TalentProfileId)
                .Select(profile => profile.UserId)
                .SingleAsync(cancellationToken);
            var companyView = Assert.Single(
                await service.GetCompanyRequestsAsync(companyUserId, cancellationToken),
                item => item.IdSolicitud == requestId);
            var talentView = Assert.Single(
                await service.GetTalentRequestsAsync(talentUserId, cancellationToken),
                item => item.IdSolicitud == requestId);
            var adminView = Assert.Single(
                await service.GetAllRequestsAsync(cancellationToken),
                item => item.IdSolicitud == requestId);
            using var publicDocument = JsonDocument.Parse(JsonSerializer.Serialize(companyView));
            var publicProperties = publicDocument.RootElement
                .EnumerateObject()
                .Select(property => property.Name)
                .Order()
                .ToArray();

            Assert.False(invalidTransition.Updated);
            Assert.Equal(
                "No se permite cambiar de 'Solicitado' a 'Seleccionado'.",
                invalidTransition.Error);
            Assert.True(validTransition.Updated);
            Assert.Null(validTransition.Error);
            Assert.Equal("Seguimiento reservado QA", updated.InternalNotes);
            Assert.Equal("Seguimiento reservado QA", adminView.NotasInternas);
            Assert.Equal("Contactado", companyView.Estado);
            Assert.Equal("Contactado", talentView.Estado);
            Assert.Contains(companyView.Historial, item => item.EstadoNuevo == "Contactado");
            Assert.DoesNotContain(
                companyView.Historial,
                item => item.Evento == "Nota interna actualizada");
            Assert.Contains(
                adminView.Historial,
                item => item.NotaInterna == "Seguimiento reservado QA");
            Assert.False(publicDocument.RootElement.GetRawText().Contains(
                "Seguimiento reservado QA",
                StringComparison.Ordinal));
            Assert.Equal(
                [
                    "empresa",
                    "estado",
                    "fecha_actualizacion",
                    "fecha_solicitud",
                    "historial",
                    "id_solicitud",
                    "id_talento"
                ],
                publicProperties);
            foreach (var historyEntry in publicDocument.RootElement
                         .GetProperty("historial")
                         .EnumerateArray())
            {
                Assert.Equal(
                    ["estado_anterior", "estado_nuevo", "evento", "fecha"],
                    historyEntry.EnumerateObject()
                        .Select(property => property.Name)
                        .Order()
                        .ToArray());
            }

            await transaction.RollbackAsync(cancellationToken);
        }

        await using var verificationScope = factory.Services.CreateAsyncScope();
        var verificationDb = verificationScope.ServiceProvider
            .GetRequiredService<ProviEmpleaDbContext>();
        var restored = await verificationDb.RecruitmentRequests
            .AsNoTracking()
            .SingleAsync(item => item.Id == requestId, cancellationToken);
        Assert.Equal(originalStatusId, restored.StatusId);
        Assert.Equal(originalNotes, restored.InternalNotes);
    }

    [Fact]
    public async Task RoleAuthorization_IsolatesTalentEndpoints()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var talent = await factory.CreateAuthenticatedClientAsync(
            "talento",
            cancellationToken);

        using var talentProfile = await talent.GetAsync(
            "/api/v1/talento/perfil",
            cancellationToken);
        using var talentExperience = await talent.GetAsync(
            "/api/v1/talento/experiencia",
            cancellationToken);
        using var talentCompanyProfile = await talent.GetAsync(
            "/api/v1/empresa/perfil",
            cancellationToken);

        Assert.Equal(HttpStatusCode.OK, talentProfile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, talentExperience.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, talentCompanyProfile.StatusCode);
    }

    [Fact]
    public async Task TalentResume_UploadsDownloadsAndEnforcesOwnership()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var storageRoot = Path.Combine(
            Path.GetTempPath(),
            $"proviemplea-cv-qa-{Guid.NewGuid():N}");
        string? originalStorageRoot = null;
        List<Guid> existingResumeIds;
        Guid ownerId;
        Guid otherTalentId;

        using (var setupScope = factory.Services.CreateScope())
        {
            var db = setupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var configuration = setupScope.ServiceProvider.GetRequiredService<IConfiguration>();
            originalStorageRoot = configuration["FileStorage:RootPath"];
            configuration["FileStorage:RootPath"] = storageRoot;
            var talentIds = await db.TalentProfiles
                .AsNoTracking()
                .Where(item => item.DeletedAt == null && item.User.DeletedAt == null)
                .OrderBy(item => item.CreatedAt)
                .Select(item => item.UserId)
                .Take(2)
                .ToListAsync(cancellationToken);
            Assert.Equal(2, talentIds.Count);
            ownerId = talentIds[0];
            otherTalentId = talentIds[1];
            existingResumeIds = await db.TalentDocuments
                .AsNoTracking()
                .Where(item =>
                    item.TalentProfile.UserId == ownerId &&
                    item.DocumentType == TalentDocumentService.ResumeType)
                .Select(item => item.Id)
                .ToListAsync(cancellationToken);
        }

        try
        {
            using var owner = await factory.CreateAuthenticatedClientAsync(ownerId, cancellationToken);
            using var otherTalent = await factory.CreateAuthenticatedClientAsync(
                otherTalentId,
                cancellationToken);
            using var company = await factory.CreateAuthenticatedClientAsync(
                "empresa",
                cancellationToken);
            var pdfBytes = "%PDF-1.4\nProviEmplea QA\n%%EOF"u8.ToArray();
            using var pdfContent = new ByteArrayContent(pdfBytes);
            pdfContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            using var form = new MultipartFormDataContent();
            form.Add(pdfContent, "archivo", "curriculum.pdf");

            using var upload = await owner.PostAsync(
                "/api/v1/talento/curriculum",
                form,
                cancellationToken);
            using var download = await owner.GetAsync(
                "/api/v1/talento/curriculum",
                cancellationToken);
            using var deniedOwner = await otherTalent.GetAsync(
                "/api/v1/talento/curriculum",
                cancellationToken);
            using var deniedRole = await company.GetAsync(
                "/api/v1/talento/curriculum",
                cancellationToken);

            Assert.Equal(HttpStatusCode.Created, upload.StatusCode);
            Assert.Equal(HttpStatusCode.OK, download.StatusCode);
            Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
            Assert.True(download.Headers.TryGetValues(
                "X-Content-Type-Options",
                out var contentTypeOptions));
            Assert.Contains("nosniff", contentTypeOptions);
            Assert.Equal(pdfBytes, await download.Content.ReadAsByteArrayAsync(cancellationToken));
            Assert.Equal(HttpStatusCode.NotFound, deniedOwner.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRole.StatusCode);

            using var verificationScope = factory.Services.CreateScope();
            var verificationDb = verificationScope.ServiceProvider
                .GetRequiredService<ProviEmpleaDbContext>();
            Assert.Equal(
                existingResumeIds.Count + 1,
                await verificationDb.TalentDocuments
                    .AsNoTracking()
                    .CountAsync(
                        item =>
                            item.TalentProfile.UserId == ownerId &&
                            item.DocumentType == TalentDocumentService.ResumeType,
                        cancellationToken));
        }
        finally
        {
            using var cleanupScope = factory.Services.CreateScope();
            var cleanupDb = cleanupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var configuration = cleanupScope.ServiceProvider.GetRequiredService<IConfiguration>();
            var currentResumes = await cleanupDb.TalentDocuments
                .Where(item =>
                    item.TalentProfile.UserId == ownerId &&
                    item.DocumentType == TalentDocumentService.ResumeType)
                .ToListAsync(CancellationToken.None);
            cleanupDb.TalentDocuments.RemoveRange(
                currentResumes.Where(item => !existingResumeIds.Contains(item.Id)));
            await cleanupDb.SaveChangesAsync(CancellationToken.None);
            configuration["FileStorage:RootPath"] = originalStorageRoot;
            if (Directory.Exists(storageRoot))
            {
                Directory.Delete(storageRoot, recursive: true);
            }
        }
    }

    [Fact]
    public async Task AdminHiredFlag_RequiresAdminAndPersistsReversal()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        Guid talentUserId;
        bool originalHired;

        using (var setupScope = factory.Services.CreateScope())
        {
            var db = setupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var target = await db.TalentIdentities
                .AsNoTracking()
                .Where(item =>
                    item.DeletedAt == null &&
                    item.TalentProfile.DeletedAt == null &&
                    item.TalentProfile.User.DeletedAt == null)
                .Select(item => new
                {
                    item.TalentProfile.UserId,
                    item.Hired
                })
                .FirstAsync(cancellationToken);
            talentUserId = target.UserId;
            originalHired = target.Hired;
        }

        using var admin = await factory.CreateAuthenticatedClientAsync("admin", cancellationToken);
        using var advisor = await factory.CreateAuthenticatedClientAsync("asesor", cancellationToken);
        try
        {
            using var denied = await advisor.PatchAsJsonAsync(
                $"/api/v1/admin/usuarios/{talentUserId}/contratado",
                new { contratado = !originalHired },
                cancellationToken);
            using var updated = await admin.PatchAsJsonAsync(
                $"/api/v1/admin/usuarios/{talentUserId}/contratado",
                new { contratado = !originalHired },
                cancellationToken);
            var deniedBody = await denied.Content.ReadAsStringAsync(cancellationToken);
            var updatedBody = await updated.Content.ReadAsStringAsync(cancellationToken);


            Assert.True(
                denied.StatusCode == HttpStatusCode.Forbidden,
                $"El asesor recibió HTTP {(int)denied.StatusCode}: {deniedBody}; administrador HTTP {(int)updated.StatusCode}: {updatedBody}");
            Assert.True(
                updated.StatusCode == HttpStatusCode.OK,
                $"El administrador recibió HTTP {(int)updated.StatusCode}: {updatedBody}");

            using var verificationScope = factory.Services.CreateScope();
            var verificationDb = verificationScope.ServiceProvider
                .GetRequiredService<ProviEmpleaDbContext>();
            Assert.Equal(
                !originalHired,
                await verificationDb.TalentIdentities
                    .AsNoTracking()
                    .Where(item => item.TalentProfile.UserId == talentUserId)
                    .Select(item => item.Hired)
                    .SingleAsync(cancellationToken));

            using var restored = await admin.PatchAsJsonAsync(
                $"/api/v1/admin/usuarios/{talentUserId}/contratado",
                new { contratado = originalHired },
                cancellationToken);
            Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
        }
        finally
        {
            using var cleanupScope = factory.Services.CreateScope();
            var cleanupDb = cleanupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var identity = await cleanupDb.TalentIdentities.SingleAsync(
                item => item.TalentProfile.UserId == talentUserId,
                CancellationToken.None);
            identity.Hired = originalHired;
            await cleanupDb.SaveChangesAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task CompanySession_IsRevokedWhenValidationIsRemoved()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        Guid companyId;
        Guid companyUserId;

        using (var setupScope = factory.Services.CreateScope())
        {
            var db = setupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var membership = await db.CompanyUsers
                .AsNoTracking()
                .Where(item =>
                    item.User.DeletedAt == null &&
                    item.Company.DeletedAt == null &&
                    item.Company.MunicipalityStatus == CompanyValidationStatus.Validated)
                .Select(item => new
                {
                    item.CompanyId,
                    item.UserId
                })
                .FirstAsync(cancellationToken);
            companyId = membership.CompanyId;
            companyUserId = membership.UserId;
        }

        using var companyClient = await factory.CreateAuthenticatedClientAsync(
            companyUserId,
            cancellationToken);
        try
        {
            using var validResponse = await companyClient.GetAsync(
                "/api/v1/empresa/perfil",
                cancellationToken);
            Assert.Equal(HttpStatusCode.OK, validResponse.StatusCode);

            using (var mutationScope = factory.Services.CreateScope())
            {
                var mutationDb = mutationScope.ServiceProvider
                    .GetRequiredService<ProviEmpleaDbContext>();
                var company = await mutationDb.Companies.SingleAsync(
                    item => item.Id == companyId,
                    cancellationToken);
                company.MunicipalityStatus = CompanyValidationStatus.Pending;
                await mutationDb.SaveChangesAsync(cancellationToken);
            }

            using var revokedResponse = await companyClient.GetAsync(
                "/api/v1/empresa/perfil",
                cancellationToken);
            Assert.Equal(HttpStatusCode.Unauthorized, revokedResponse.StatusCode);
        }
        finally
        {
            using var cleanupScope = factory.Services.CreateScope();
            var cleanupDb = cleanupScope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var company = await cleanupDb.Companies.SingleAsync(
                item => item.Id == companyId,
                CancellationToken.None);
            company.MunicipalityStatus = CompanyValidationStatus.Validated;
            await cleanupDb.SaveChangesAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task CreateAdmin_PersistsInsideTransactionAndRollsBack()
    {
        var email = $"qa-auto-{Guid.NewGuid():N}@example.invalid";
        var cancellationToken = TestContext.Current.CancellationToken;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var service = scope.ServiceProvider.GetRequiredService<AdminUserService>();

                Assert.True(await service.CreateAdminAsync(
                    email,
                    "QaTemporal2026!",
                    cancellationToken));
                Assert.True(await db.Users.AnyAsync(
                    user => user.Email == email,
                    cancellationToken));
                Assert.False(await service.CreateAdminAsync(
                    email,
                    "QaTemporal2026!",
                    cancellationToken));
            }
            finally
            {
                await transaction.RollbackAsync(cancellationToken);
            }
        }

        await using var verificationScope = factory.Services.CreateAsyncScope();
        var verificationDb = verificationScope.ServiceProvider
            .GetRequiredService<ProviEmpleaDbContext>();
        Assert.False(await verificationDb.Users
            .AsNoTracking()
            .AnyAsync(user => user.Email == email, cancellationToken));
    }

    private static FormFile CreateFormFile(
        byte[] content,
        string fileName,
        string contentType) =>
        new(new MemoryStream(content), 0, content.Length, "archivo", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };

    private static string CreateTestToken(
        JwtSettings settings,
        AuthenticatedUser user,
        string role,
        DateTime notBefore,
        DateTime expires,
        string? issuer = null,
        string? audience = null)
    {
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer ?? settings.Issuer,
            audience ?? settings.Audience,
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.IdUsuario.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
                new Claim(ClaimTypes.Email, user.Correo),
                new Claim(ClaimTypes.Role, role)
            ],

            notBefore,
            expires,
            credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private sealed record HealthResponse(string Status);
}