using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProviEmplea.Web.Contracts;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Data.Entities;
using ProviEmplea.Web.Services;

namespace ProviEmplea.IntegrationTests;

public sealed class AdditionalWorkflowIntegrationTests(OracleApplicationFactory factory)
    : IClassFixture<OracleApplicationFactory>
{
    [Fact]
    public async Task DifferentCompanies_CannotReadOrModifyEachOthersProfilesOrRequests()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var suffix = Guid.NewGuid().ToString("N")[..10];
        var firstEmail = $"qa.aislamiento.a.{suffix}@example.invalid";
        var secondEmail = $"qa.aislamiento.b.{suffix}@example.invalid";

        try
        {
            EnsureRecoveryTarget();
            var first = await RegisterCompanyAsync(firstEmail, $"Empresa A {suffix}", CreateValidRut(), cancellationToken);
            var second = await RegisterCompanyAsync(secondEmail, $"Empresa B {suffix}", CreateValidRut(), cancellationToken);
            await ValidateCompaniesAsync([first.IdUsuario, second.IdUsuario], cancellationToken);

            using var firstClient = await factory.CreateAuthenticatedClientAsync(first.IdUsuario, cancellationToken);
            using var secondClient = await factory.CreateAuthenticatedClientAsync(second.IdUsuario, cancellationToken);
            var firstProfile = await GetProfileAsync(firstClient, cancellationToken);
            var secondProfile = await GetProfileAsync(secondClient, cancellationToken);
            Assert.NotEqual(firstProfile.IdEmpresa, secondProfile.IdEmpresa);

            var firstUpdate = CreateProfileUpdate(firstProfile, $"Empresa A actualizada {suffix}");
            using var updateResponse = await firstClient.PutAsJsonAsync(
                "/api/v1/empresa/perfil",
                firstUpdate,
                cancellationToken);
            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

            var updatedFirst = await GetProfileAsync(firstClient, cancellationToken);
            var untouchedSecond = await GetProfileAsync(secondClient, cancellationToken);
            Assert.Equal(firstProfile.IdEmpresa, updatedFirst.IdEmpresa);
            Assert.Equal(firstUpdate.NombreEmpresa, updatedFirst.NombreEmpresa);
            Assert.Equal(secondProfile.IdEmpresa, untouchedSecond.IdEmpresa);
            Assert.Equal(secondProfile.NombreEmpresa, untouchedSecond.NombreEmpresa);

            Guid talentId;
            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
                talentId = await db.TalentProfiles.AsNoTracking()
                    .Where(profile => profile.DeletedAt == null &&
                                      profile.User.DeletedAt == null &&
                                      profile.User.ValidationStatus == "Aprobado")
                    .Select(profile => profile.Id)
                    .FirstAsync(cancellationToken);
            }

            using var firstRequestResponse = await firstClient.PostAsJsonAsync(
                "/api/v1/empresa/solicitudes",
                new CreateRecruitmentRequest { IdTalento = talentId },
                cancellationToken);
            using var secondRequestResponse = await secondClient.PostAsJsonAsync(
                "/api/v1/empresa/solicitudes",
                new CreateRecruitmentRequest { IdTalento = talentId },
                cancellationToken);
            Assert.Equal(HttpStatusCode.Created, firstRequestResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Created, secondRequestResponse.StatusCode);

            Guid firstRequestId;
            Guid secondRequestId;
            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
                firstRequestId = await db.RecruitmentRequests.AsNoTracking()
                    .Where(request => request.CompanyId == firstProfile.IdEmpresa && request.TalentProfileId == talentId)
                    .Select(request => request.Id)
                    .SingleAsync(cancellationToken);
                secondRequestId = await db.RecruitmentRequests.AsNoTracking()
                    .Where(request => request.CompanyId == secondProfile.IdEmpresa && request.TalentProfileId == talentId)
                    .Select(request => request.Id)
                    .SingleAsync(cancellationToken);
            }

            var firstRequests = await GetRequestsAsync(firstClient, cancellationToken);
            var secondRequests = await GetRequestsAsync(secondClient, cancellationToken);
            Assert.Contains(firstRequests, request => request.IdSolicitud == firstRequestId);
            Assert.DoesNotContain(firstRequests, request => request.IdSolicitud == secondRequestId);
            Assert.Contains(secondRequests, request => request.IdSolicitud == secondRequestId);
            Assert.DoesNotContain(secondRequests, request => request.IdSolicitud == firstRequestId);
        }
        finally
        {
            await CleanupCompaniesAsync([firstEmail, secondEmail]);
        }
    }

    [Fact]
    public async Task MunicipalDecisions_RequireAuthorizedAssignedActorAndPersistHistory()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var suffix = Guid.NewGuid().ToString("N")[..10];
        var email = $"qa.permisos.{suffix}@example.invalid";
        const string reason = "La razón social no coincide con el SII";
        const string comment = "Corrección requerida por la comprobación de permisos QA.";

        try
        {
            EnsureRecoveryTarget();
            var companyUser = await RegisterCompanyAsync(email, $"Empresa Permisos {suffix}", CreateValidRut(), cancellationToken);
            Guid companyId;
            Guid adminId;
            Guid advisorId;
            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
                companyId = await db.CompanyUsers.AsNoTracking()
                    .Where(item => item.UserId == companyUser.IdUsuario)
                    .Select(item => item.CompanyId)
                    .SingleAsync(cancellationToken);
                adminId = await db.Users.AsNoTracking()
                    .Where(user => user.Role.Name == "admin" && user.DeletedAt == null)
                    .Select(user => user.Id)
                    .FirstAsync(cancellationToken);
                advisorId = await db.Users.AsNoTracking()
                    .Where(user => user.Role.Name == "asesor" && user.DeletedAt == null)
                    .Select(user => user.Id)
                    .FirstAsync(cancellationToken);
            }

            using var talentClient = await factory.CreateAuthenticatedClientAsync("talento", cancellationToken);
            using var advisorClient = await factory.CreateAuthenticatedClientAsync(advisorId, cancellationToken);
            using var forbiddenDetail = await talentClient.GetAsync($"/admin/empresas/{companyId}", cancellationToken);
            using var allowedDetail = await advisorClient.GetAsync($"/admin/empresas/{companyId}", cancellationToken);
            Assert.Equal(HttpStatusCode.Forbidden, forbiddenDetail.StatusCode);
            Assert.Equal(HttpStatusCode.OK, allowedDetail.StatusCode);
            Assert.DoesNotContain("company-reject-form", await allowedDetail.Content.ReadAsStringAsync(cancellationToken));

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var assignmentService = scope.ServiceProvider.GetRequiredService<ReviewCaseAssignmentService>();
                var companyService = scope.ServiceProvider.GetRequiredService<CompanyService>();
                var assignment = await assignmentService.TakeCompanyAsync(companyId, adminId, cancellationToken);
                Assert.True(assignment.Succeeded);

                var wrongActor = await companyService.ReviewCompanyAsync(
                    companyId,
                    advisorId,
                    "rechazar",
                    reason,
                    comment,
                    cancellationToken);
                Assert.False(wrongActor.Updated);
                Assert.Equal("Debes tomar el caso antes de registrar una decisión.", wrongActor.Error);

                var missingReason = await companyService.ReviewCompanyAsync(
                    companyId,
                    adminId,
                    "rechazar",
                    null,
                    comment,
                    cancellationToken);
                Assert.False(missingReason.Updated);
                Assert.Equal("El motivo y el comentario son obligatorios para rechazar o solicitar contacto.", missingReason.Error);

                var authorized = await companyService.ReviewCompanyAsync(
                    companyId,
                    adminId,
                    "rechazar",
                    reason,
                    comment,
                    cancellationToken);
                Assert.True(authorized.Updated);
                Assert.Equal(CompanyValidationStatus.Rejected, authorized.Status);
            }

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
                var persisted = await db.Companies.AsNoTracking()
                    .Where(company => company.Id == companyId)
                    .Select(company => new
                    {
                        company.MunicipalityStatus,
                        History = company.ValidationHistory.Select(item => new { item.Reason, item.Comment, item.AdminUserId }).ToList()
                    })
                    .SingleAsync(cancellationToken);
                Assert.Equal(CompanyValidationStatus.Rejected, persisted.MunicipalityStatus);
                var history = Assert.Single(persisted.History, item => item.AdminUserId == adminId);
                Assert.Equal(reason, history.Reason);
                Assert.Equal(comment, history.Comment);
                Assert.Equal(adminId, history.AdminUserId);
            }
        }
        finally
        {
            await CleanupCompaniesAsync([email]);
        }
    }

    private void EnsureRecoveryTarget()
    {
        var connection = factory.Services.GetRequiredService<IConfiguration>().GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("Falta la conexión Oracle de Recovery.");
        string[] required = ["Server=localhost", "Port=1521", "User Id=PROVIEMPLEA", "Service Name=ORCLCDB", "Direct=True"];
        if (required.Any(value => !connection.Contains(value, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("La prueba de integración no apunta al Oracle Recovery local esperado.");
        }
    }

    private async Task<RegisteredUser> RegisterCompanyAsync(
        string email,
        string name,
        string rut,
        CancellationToken cancellationToken)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var communeId = await db.Communes.AsNoTracking().Select(item => item.Id).FirstAsync(cancellationToken);
        return await scope.ServiceProvider.GetRequiredService<AuthService>().RegisterCompanyAsync(
            new RegisterCompanyRequest
            {
                Correo = email,
                Password = "QaTemporal2026!",
                RutEmpresa = rut,
                NombreEmpresa = name,
                IdRubro = 1,
                IdTipoEmpresa = 1,
                NombresContacto = "Contacto",
                ApellidosContacto = "Ficticio",
                CargoContacto = "Representante",
                TelefonoContacto = "+56912345678",
                Direccion = "Dirección ficticia 123",
                IdComuna = communeId,
                TelefonoEmpresa = "+56223456789",
                Descripcion = "Empresa ficticia creada exclusivamente por QA.",
                AceptaTerminos = true
            },
            cancellationToken) ?? throw new InvalidOperationException("No fue posible crear la empresa ficticia de QA.");
    }

    private async Task ValidateCompaniesAsync(Guid[] userIds, CancellationToken cancellationToken)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var companies = await db.CompanyUsers
            .Where(item => userIds.Contains(item.UserId))
            .Select(item => item.Company)
            .ToListAsync(cancellationToken);
        Assert.Equal(userIds.Length, companies.Count);
        foreach (var company in companies)
        {
            company.MunicipalityStatus = CompanyValidationStatus.Validated;
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private static UpdateCompanyProfileRequest CreateProfileUpdate(CompanyProfileResponse profile, string name) =>
        new()
        {
            NombreEmpresa = name,
            Presentacion = profile.Presentacion,
            Beneficios = profile.Beneficios,
            TelefonoContacto = profile.TelefonoContacto ?? "+56912345678",
            Direccion = profile.Direccion ?? "Dirección ficticia 123",
            IdComuna = profile.IdComuna ?? 1,
            TelefonoEmpresa = profile.TelefonoEmpresa ?? "+56223456789",
            SitioWeb = profile.SitioWeb,
            IdRubro = profile.IdRubro,
            IdTipoEmpresa = profile.IdTipoEmpresa,
            NombresContacto = profile.NombresContacto ?? "Contacto",
            ApellidosContacto = profile.ApellidosContacto ?? "Ficticio",
            CargoContacto = profile.CargoContacto ?? "Representante"
        };

    private static async Task<CompanyProfileResponse> GetProfileAsync(
        HttpClient client,
        CancellationToken cancellationToken)
    {
        using var response = await client.GetAsync("/api/v1/empresa/perfil", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<CompanyProfileResponse>>(cancellationToken);
        return Assert.IsType<CompanyProfileResponse>(body?.Data);
    }

    private static async Task<IReadOnlyList<RecruitmentRequestResponse>> GetRequestsAsync(
        HttpClient client,
        CancellationToken cancellationToken)
    {
        using var response = await client.GetAsync("/api/v1/empresa/solicitudes", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<IReadOnlyList<RecruitmentRequestResponse>>>(cancellationToken);
        return Assert.IsAssignableFrom<IReadOnlyList<RecruitmentRequestResponse>>(body?.Data);
    }

    private async Task CleanupCompaniesAsync(string[] emails)
    {
        EnsureRecoveryTarget();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var memberships = await db.CompanyUsers
            .Where(item => emails.Contains(item.User.Email))
            .ToListAsync(CancellationToken.None);
        foreach (var membership in memberships)
        {
            var requests = await db.RecruitmentRequests.Where(item => item.CompanyId == membership.CompanyId).ToListAsync(CancellationToken.None);
            var requestIds = requests.Select(item => item.Id).ToArray();
            db.RecruitmentRequestHistories.RemoveRange(await db.RecruitmentRequestHistories.Where(item => requestIds.Contains(item.RecruitmentRequestId)).ToListAsync(CancellationToken.None));
            db.RecruitmentRequests.RemoveRange(requests);
            db.ReviewAssignmentHistory.RemoveRange(await db.ReviewAssignmentHistory.Where(item => item.CompanyId == membership.CompanyId).ToListAsync(CancellationToken.None));
            db.CompanyValidationHistory.RemoveRange(await db.CompanyValidationHistory.Where(item => item.CompanyId == membership.CompanyId).ToListAsync(CancellationToken.None));
            db.CompanyUsers.Remove(membership);
            var company = await db.Companies.SingleAsync(item => item.Id == membership.CompanyId, CancellationToken.None);
            var user = await db.Users.SingleAsync(item => item.Id == membership.UserId, CancellationToken.None);
            db.Companies.Remove(company);
            db.Users.Remove(user);
        }
        await db.SaveChangesAsync(CancellationToken.None);
    }

    private static string CreateValidRut()
    {
        var body = Random.Shared.Next(10_000_000, 99_999_999).ToString();
        var sum = 0;
        var factor = 2;
        for (var index = body.Length - 1; index >= 0; index--)
        {
            sum += (body[index] - '0') * factor;
            factor = factor == 7 ? 2 : factor + 1;
        }
        var value = 11 - sum % 11;
        var verifier = value switch { 11 => "0", 10 => "K", _ => value.ToString() };
        return $"{body}-{verifier}";
    }
}
