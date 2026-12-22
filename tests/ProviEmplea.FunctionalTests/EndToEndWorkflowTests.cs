using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Services;

namespace ProviEmplea.FunctionalTests;

public sealed class FunctionalOracleFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseEnvironment("Development");

    public void EnsureRecoveryTarget()
    {
        var connection = Services.GetRequiredService<IConfiguration>().GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("Falta la conexión Oracle de Recovery.");
        string[] required = ["Server=localhost", "Port=1521", "User Id=PROVIEMPLEA", "Service Name=ORCLCDB", "Direct=True"];
        if (required.Any(value => !connection.Contains(value, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("La prueba funcional no apunta al Oracle Recovery local esperado.");
        }
    }

}

public sealed class EndToEndWorkflowTests(FunctionalOracleFactory factory)
    : PageTest, IClassFixture<FunctionalOracleFactory>
{
    private static readonly string FixtureAdminEmail = GetRequiredEnvironmentVariable("PROVIEMPLEA_QA_ADMIN_EMAIL");
    private static readonly string FixturePassword = GetRequiredEnvironmentVariable("PROVIEMPLEA_QA_PASSWORD");
    private const string NewAccountPassword = "QaTemporal2026!";
    private static readonly string BaseUrl =
        (Environment.GetEnvironmentVariable("PROVIEMPLEA_BASE_URL") ?? "http://127.0.0.1:5087").TrimEnd('/');

    [Fact]
    public async Task Talent_RegistrationApprovalAndResumeLifecycle_WorkEndToEnd()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var suffix = Guid.NewGuid().ToString("N")[..10];
        var email = $"qa.talento.{suffix}@example.invalid";
        var fullName = $"Talento QA {suffix}";
        var proofPath = CreatePdfFile($"certificado-{suffix}");
        var firstResumePath = CreatePdfFile($"curriculum-uno-{suffix}");
        var secondResumePath = CreatePdfFile($"curriculum-dos-{suffix}");
        var invalidResumePath = Path.Combine(Path.GetTempPath(), $"curriculum-{suffix}.txt");
        await File.WriteAllTextAsync(invalidResumePath, "no es un PDF", cancellationToken);

        try
        {
            factory.EnsureRecoveryTarget();
            await Page.GotoAsync($"{BaseUrl}/registro/talento");
            await Page.Locator("#Input_Nombres").FillAsync("Talento");
            await Page.Locator("#Input_Apellidos").FillAsync($"QA {suffix}");
            await Page.Locator("#Input_Rut").FillAsync(CreateValidRut());
            await Page.Locator("#Input_FechaNacimiento").FillAsync("1990-01-01");
            await Page.Locator("#Input_Telefono").FillAsync("+56912345678");
            await Page.Locator("#Input_Correo").FillAsync(email);
            await Page.Locator("#Input_Password").FillAsync(NewAccountPassword);
            await Page.Locator("#Input_ConfirmarPassword").FillAsync(NewAccountPassword);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Crear cuenta y continuar al paso 2" }).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/registro/talento/certificado/?$"));

            await Page.Locator("#Certificado").SetInputFilesAsync(proofPath);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Enviar a validación" }).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/registro/talento/en-validacion/?$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Tu certificado está en validación" })).ToBeVisibleAsync();

            await AuthenticateFixtureAsync(FixtureAdminEmail, cancellationToken);
            await Page.GotoAsync($"{BaseUrl}/admin/bandeja?tipo=talentos");
            var row = Page.Locator("#talents-table tbody tr").Filter(new() { HasText = fullName });
            await Expect(row).ToHaveCountAsync(1);
            await row.GetByRole(AriaRole.Button, new() { Name = "Tomar caso" }).ClickAsync();
            await Page.Locator("input[name=nameAndRutMatch]").CheckAsync();
            await Page.Locator("input[name=addressInProvidencia]").CheckAsync();
            await Page.Locator("input[name=proofIsValid]").CheckAsync();
            await Page.GetByRole(AriaRole.Button, new() { Name = "Aprobar", Exact = true }).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/admin/bandeja"));

            await LoginAsync(email, NewAccountPassword);
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/talento/perfil/?$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Mi perfil laboral" })).ToBeVisibleAsync();

            await Page.Locator("#Curriculum").SetInputFilesAsync(invalidResumePath);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar currículum" }).ClickAsync();
            await Expect(Page.GetByText("Formato no permitido. El currículum debe estar en PDF.")).ToBeVisibleAsync();

            await UploadResumeAsync(firstResumePath);
            await AssertDownloadedResumeAsync(await File.ReadAllBytesAsync(firstResumePath, cancellationToken));
            await UploadResumeAsync(secondResumePath);
            await AssertDownloadedResumeAsync(await File.ReadAllBytesAsync(secondResumePath, cancellationToken));

            await using var scope = factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var state = await db.Users.AsNoTracking()
                .Where(user => user.Email == email)
                .Select(user => new
                {
                    user.ValidationStatus,
                    Proofs = user.TalentProfile!.Documents.Count(document => document.DocumentType == TalentDocumentService.ProofOfResidenceType),
                    Resumes = user.TalentProfile!.Documents.Count(document => document.DocumentType == TalentDocumentService.ResumeType)
                })
                .SingleAsync(cancellationToken);
            Assert.Equal("Aprobado", state.ValidationStatus);
            Assert.Equal(1, state.Proofs);
            Assert.Equal(2, state.Resumes);
        }
        finally
        {
            await CleanupUserAsync(email);
            DeleteFiles(proofPath, firstResumePath, secondResumePath, invalidResumePath);
        }
    }

    [Fact]
    public async Task Company_RegistrationPendingApprovalAndNewLogin_WorkEndToEnd()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var suffix = Guid.NewGuid().ToString("N")[..10];
        var email = $"qa.empresa.{suffix}@example.invalid";
        var companyName = $"Empresa QA {suffix}";

        try
        {
            factory.EnsureRecoveryTarget();
            await RegisterCompanyAsync(email, companyName, CreateValidRut());
            await LoginAsync(email, NewAccountPassword);
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/login/?$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Tu empresa aún está en revisión" })).ToBeVisibleAsync();

            await AuthenticateFixtureAsync(FixtureAdminEmail, cancellationToken);
            await Page.GotoAsync($"{BaseUrl}/admin/bandeja?tipo=empresas");
            var row = Page.Locator("#companies-table tbody tr").Filter(new() { HasText = companyName });
            await Expect(row).ToHaveCountAsync(1);
            await row.GetByRole(AriaRole.Button, new() { Name = "Tomar caso" }).ClickAsync();
            var checks = Page.Locator("input[data-sii-check]");
            for (var index = 0; index < await checks.CountAsync(); index++)
            {
                await checks.Nth(index).CheckAsync();
            }
            await Page.Locator("#open-approve-dialog").ClickAsync();
            await Page.Locator("#approval-note").FillAsync("Aprobación funcional QA sin conexión externa al SII.");
            await Page.Locator("#confirm-approve-company").ClickAsync();
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/admin/bandeja"));

            await LoginAsync(email, NewAccountPassword);
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/empresa/inicio/?$"));
            await Expect(Page.GetByText("Tu empresa fue validada", new() { Exact = false })).ToBeVisibleAsync();

            await using var scope = factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var state = await db.CompanyUsers.AsNoTracking()
                .Where(membership => membership.User.Email == email)
                .Select(membership => new
                {
                    membership.Company.MunicipalityStatus,
                    History = membership.Company.ValidationHistory.Count
                })
                .SingleAsync(cancellationToken);
            Assert.Equal("Validada", state.MunicipalityStatus);
            Assert.Equal(2, state.History);
        }
        finally
        {
            await CleanupUserAsync(email);
        }
    }

    [Fact]
    public async Task AdministratorCreation_ValidatesRequiredFieldsAndDuplicateEmail()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var email = $"qa.admin.{Guid.NewGuid():N}@example.invalid";
        const string password = "QaAdminTemporal2026!";

        try
        {
            factory.EnsureRecoveryTarget();
            await AuthenticateFixtureAsync(FixtureAdminEmail, cancellationToken);
            await Page.GotoAsync($"{BaseUrl}/admin/usuarios/nuevo");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Crear cuenta administradora" }).ClickAsync();
            await Expect(Page.GetByText("Ingresa el correo del administrador.")).ToBeVisibleAsync();
            await Expect(Page.GetByText("Ingresa una contraseña.")).ToBeVisibleAsync();
            await Expect(Page.GetByText("Repite la contraseña.")).ToBeVisibleAsync();

            await FillAdminFormAsync(email, password);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Crear cuenta administradora" }).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/admin/funcionarios/?$"));
            await Expect(Page.GetByText("Administrador creado correctamente.")).ToBeVisibleAsync();

            await LoginAsync(email, password);
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/admin/bandeja/?$"));

            await AuthenticateFixtureAsync(FixtureAdminEmail, cancellationToken);
            await Page.GotoAsync($"{BaseUrl}/admin/usuarios/nuevo");
            await FillAdminFormAsync(email, password);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Crear cuenta administradora" }).ClickAsync();
            await Expect(Page.GetByText("Este correo ya tiene una cuenta.")).ToBeVisibleAsync();
        }
        finally
        {
            await CleanupUserAsync(email);
        }
    }

    [Fact]
    public async Task CompanyRejection_RequiresReasonAndPersistsHistory()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var suffix = Guid.NewGuid().ToString("N")[..10];
        var email = $"qa.empresa.rechazo.{suffix}@example.invalid";
        var companyName = $"Empresa Rechazo QA {suffix}";
        const string comment = "Corrige la razón social antes de reenviar la solicitud.";

        try
        {
            factory.EnsureRecoveryTarget();
            await RegisterCompanyAsync(email, companyName, CreateValidRut());
            await AuthenticateFixtureAsync(FixtureAdminEmail, cancellationToken);
            await Page.GotoAsync($"{BaseUrl}/admin/bandeja?tipo=empresas");
            var row = Page.Locator("#companies-table tbody tr").Filter(new() { HasText = companyName });
            await row.GetByRole(AriaRole.Button, new() { Name = "Tomar caso" }).ClickAsync();
            await Page.GetByRole(AriaRole.Button, new() { Name = "No aprobar..." }).ClickAsync();
            await Page.Locator("input[value=corregible_razon_social]").CheckAsync();
            await Page.Locator("#decision-comment").FillAsync(comment);
            await Page.Locator("#confirm-company-decision").ClickAsync();
            await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/admin/bandeja"));

            await LoginAsync(email, NewAccountPassword);
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Falta corregir los datos de tu empresa" })).ToBeVisibleAsync();
            await Expect(Page.GetByText(comment)).ToBeVisibleAsync();

            await using var scope = factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
            var state = await db.CompanyUsers.AsNoTracking()
                .Where(membership => membership.User.Email == email)
                .Select(membership => new
                {
                    membership.Company.MunicipalityStatus,
                    History = membership.Company.ValidationHistory.Select(item => new { item.Reason, item.Comment }).ToList()
                })
                .SingleAsync(cancellationToken);
            Assert.Equal("Rechazada", state.MunicipalityStatus);
            var history = Assert.Single(state.History, item => item.Reason is not null);
            Assert.Equal("La razón social no coincide con el SII", history.Reason);
            Assert.Equal(comment, history.Comment);
        }
        finally
        {
            await CleanupUserAsync(email);
        }
    }

    private Task AuthenticateFixtureAsync(string email, CancellationToken _) =>
        LoginAsync(email, FixturePassword);

    private async Task LoginAsync(string email, string password)
    {
        await Context.ClearCookiesAsync();
        await Page.GotoAsync($"{BaseUrl}/login");
        await Page.Locator("#Input_Correo").FillAsync(email);
        await Page.Locator("#Input_Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Ingresar" }).ClickAsync();
    }

    private async Task RegisterCompanyAsync(string email, string companyName, string rut)
    {
        await Context.ClearCookiesAsync();
        await Page.GotoAsync($"{BaseUrl}/registro/empresa");
        await Page.Locator("#Input_Correo").FillAsync(email);
        await Page.Locator("#Input_Password").FillAsync(NewAccountPassword);
        await Page.Locator("#Input_ConfirmarPassword").FillAsync(NewAccountPassword);
        await Page.Locator("#Input_NombresContacto").FillAsync("Contacto");
        await Page.Locator("#Input_ApellidosContacto").FillAsync("Ficticio");
        await Page.Locator("#Input_CargoContacto").FillAsync("Representante");
        await Page.Locator("#Input_TelefonoContacto").FillAsync("912345678");
        await Page.Locator("#Input_AceptaTerminos").CheckAsync();
        await Page.Locator("button[data-next='2']").ClickAsync();
        await Page.Locator("#Input_RutEmpresa").FillAsync(rut);
        await Page.Locator("#Input_NombreEmpresa").FillAsync(companyName);
        await Page.Locator("#Input_IdRubro").SelectOptionAsync("1");
        await Page.Locator("#Input_IdTipoEmpresa").SelectOptionAsync("1");
        await Page.Locator("#Input_Direccion").FillAsync("Dirección ficticia 123");
        await Page.Locator("#Input_IdComuna").SelectOptionAsync(new SelectOptionValue { Index = 1 });
        await Page.Locator("#Input_TelefonoEmpresa").FillAsync("223456789");
        await Page.Locator("#Input_Descripcion").FillAsync("Empresa ficticia creada exclusivamente por QA.");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Enviar a validación" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/registro/empresa/enviada/?$"));
        await Expect(Page.GetByText(companyName)).ToBeVisibleAsync();
    }

    private async Task FillAdminFormAsync(string email, string password)
    {
        await Page.Locator("#Input_Correo").FillAsync(email);
        await Page.Locator("#Input_Password").FillAsync(password);
        await Page.Locator("#Input_ConfirmarPassword").FillAsync(password);
    }

    private async Task UploadResumeAsync(string path)
    {
        await Page.Locator("#Curriculum").SetInputFilesAsync(path);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar currículum" }).ClickAsync();
        await Expect(Page.GetByText("Tu currículum PDF se guardó correctamente.")).ToBeVisibleAsync();
    }

    private async Task AssertDownloadedResumeAsync(byte[] expected)
    {
        var section = Page.Locator("section.content-card").Filter(new() { HasText = "Currículum Vitae" });
        var download = await Page.RunAndWaitForDownloadAsync(
            () => section.GetByRole(AriaRole.Link, new() { Name = "Descargar" }).ClickAsync());
        var path = await download.PathAsync();
        Assert.NotNull(path);
        Assert.Equal(expected, await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    private async Task CleanupUserAsync(string email)
    {
        factory.EnsureRecoveryTarget();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProviEmpleaDbContext>();
        var user = await db.Users.SingleOrDefaultAsync(item => item.Email == email, CancellationToken.None);
        if (user is null)
        {
            return;
        }

        var files = new List<string>();
        var profile = await db.TalentProfiles.SingleOrDefaultAsync(item => item.UserId == user.Id, CancellationToken.None);
        if (profile is not null)
        {
            var documents = await db.TalentDocuments.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None);
            var storageRoot = scope.ServiceProvider.GetRequiredService<TalentDocumentService>().StorageRoot;
            files.AddRange(documents.Select(document => Path.Combine(storageRoot, document.StorageKey)));
            var requests = await db.RecruitmentRequests.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None);
            var requestIds = requests.Select(item => item.Id).ToArray();
            db.RecruitmentRequestHistories.RemoveRange(await db.RecruitmentRequestHistories.Where(item => requestIds.Contains(item.RecruitmentRequestId)).ToListAsync(CancellationToken.None));
            db.RecruitmentRequests.RemoveRange(requests);
            db.ReviewAssignmentHistory.RemoveRange(await db.ReviewAssignmentHistory.Where(item => item.TalentUserId == user.Id).ToListAsync(CancellationToken.None));
            db.TalentDocuments.RemoveRange(documents);
            db.TalentCompetencies.RemoveRange(await db.TalentCompetencies.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None));
            db.TalentLanguages.RemoveRange(await db.TalentLanguages.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None));
            db.WorkExperiences.RemoveRange(await db.WorkExperiences.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None));
            db.TalentEducations.RemoveRange(await db.TalentEducations.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None));
            db.TalentTrainings.RemoveRange(await db.TalentTrainings.Where(item => item.TalentProfileId == profile.Id).ToListAsync(CancellationToken.None));
            var identity = await db.TalentIdentities.SingleOrDefaultAsync(item => item.TalentProfileId == profile.Id, CancellationToken.None);
            if (identity is not null) db.TalentIdentities.Remove(identity);
            db.TalentProfiles.Remove(profile);
        }

        var membership = await db.CompanyUsers.SingleOrDefaultAsync(item => item.UserId == user.Id, CancellationToken.None);
        if (membership is not null)
        {
            var companyId = membership.CompanyId;
            var requests = await db.RecruitmentRequests.Where(item => item.CompanyId == companyId).ToListAsync(CancellationToken.None);
            var requestIds = requests.Select(item => item.Id).ToArray();
            db.RecruitmentRequestHistories.RemoveRange(await db.RecruitmentRequestHistories.Where(item => requestIds.Contains(item.RecruitmentRequestId)).ToListAsync(CancellationToken.None));
            db.RecruitmentRequests.RemoveRange(requests);
            db.ReviewAssignmentHistory.RemoveRange(await db.ReviewAssignmentHistory.Where(item => item.CompanyId == companyId).ToListAsync(CancellationToken.None));
            db.CompanyValidationHistory.RemoveRange(await db.CompanyValidationHistory.Where(item => item.CompanyId == companyId).ToListAsync(CancellationToken.None));
            db.CompanyUsers.Remove(membership);
            var company = await db.Companies.SingleAsync(item => item.Id == companyId, CancellationToken.None);
            db.Companies.Remove(company);
        }

        var staff = await db.StaffProfiles.SingleOrDefaultAsync(item => item.UserId == user.Id, CancellationToken.None);
        if (staff is not null) db.StaffProfiles.Remove(staff);
        db.Users.Remove(user);
        await db.SaveChangesAsync(CancellationToken.None);
        DeleteFiles(files.ToArray());
    }

    private static string GetRequiredEnvironmentVariable(string name) =>
        Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException($"Define la variable de entorno {name}.");

    private static string CreatePdfFile(string name)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{name}.pdf");
        File.WriteAllBytes(path, Encoding.ASCII.GetBytes($"%PDF-1.4\n% ProviEmplea QA {name}\n%%EOF"));
        return path;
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

    private static void DeleteFiles(params string[] paths)
    {
        foreach (var path in paths.Where(File.Exists))
        {
            File.Delete(path);
        }
    }
}
