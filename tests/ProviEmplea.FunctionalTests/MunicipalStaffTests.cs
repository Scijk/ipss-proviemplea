using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using System.Text.RegularExpressions;

namespace ProviEmplea.FunctionalTests;

public sealed class MunicipalStaffTests : PageTest
{
    private static readonly string BaseUrl =
        (Environment.GetEnvironmentVariable("PROVIEMPLEA_BASE_URL")
            ?? "http://localhost:5000").TrimEnd('/');

    [Fact]
    public async Task Administrator_CanOpenSharedInboxAndStaffDirectory()
    {
        await LoginAsync("PROVIEMPLEA_QA_ADMIN_EMAIL");

        await Expect(Page).ToHaveURLAsync(
            new Regex($"^{Regex.Escape(BaseUrl)}/admin/bandeja/?$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Bandeja de validación" }))
            .ToBeVisibleAsync();

        var staffResponse = await Page.GotoAsync($"{BaseUrl}/admin/funcionarios");

        Assert.NotNull(staffResponse);
        Assert.Equal(200, staffResponse.Status);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Administrar funcionarios" }))
            .ToBeVisibleAsync();
    }

    [Fact]
    public async Task Advisor_CanOpenReviewQueuesButNotAdministratorPages()
    {
        await LoginAsync("PROVIEMPLEA_QA_ADVISOR_EMAIL");

        await Expect(Page).ToHaveURLAsync(new Regex($"^{Regex.Escape(BaseUrl)}/admin/bandeja/?$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Bandeja de validación" }))
            .ToBeVisibleAsync();

        var dashboardResponse = await Page.GotoAsync($"{BaseUrl}/admin");
        var staffResponse = await Page.GotoAsync($"{BaseUrl}/admin/funcionarios");
        var requestsResponse = await Page.GotoAsync($"{BaseUrl}/admin/solicitudes");

        Assert.NotNull(dashboardResponse);
        Assert.NotNull(staffResponse);
        Assert.NotNull(requestsResponse);
        Assert.Equal(403, dashboardResponse.Status);
        Assert.Equal(403, staffResponse.Status);
        Assert.Equal(200, requestsResponse.Status);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Solicitudes de empresas" }))
            .ToBeVisibleAsync();
    }

    [Fact]
    public async Task Talent_CanOpenOwnProfileButNotStaffOrCompanyAreas()
    {
        var email = GetRequiredEnvironmentVariable("PROVIEMPLEA_QA_TALENT_EMAIL");
        await LoginAsync("PROVIEMPLEA_QA_TALENT_EMAIL");

        await Expect(Page).ToHaveURLAsync(
            new Regex($"^{Regex.Escape(BaseUrl)}/talento/perfil/?$"));
        await Expect(Page.GetByRole(
                AriaRole.Heading,
                new() { Name = "Mi perfil laboral" }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByRole(
                AriaRole.Heading,
                new() { Name = "Experiencia laboral" }))
            .ToBeVisibleAsync();
        await Expect(Page.Locator("input[readonly]")).ToHaveValueAsync(email);
        await Expect(Page.Locator("#Certificado")).ToHaveAttributeAsync(
            "accept",
            ".pdf,.doc,.docx,.jpg,.jpeg,.png");

        var companyResponse = await Page.GotoAsync($"{BaseUrl}/empresa/perfil");
        var staffResponse = await Page.GotoAsync($"{BaseUrl}/admin/bandeja");

        Assert.NotNull(companyResponse);
        Assert.NotNull(staffResponse);
        Assert.Equal(403, companyResponse.Status);
        Assert.Equal(403, staffResponse.Status);
    }

    [Fact]
    public async Task ValidatedCompany_CanOpenProfileShowcaseAndRequests()
    {
        await LoginAsync("PROVIEMPLEA_QA_COMPANY_EMAIL");

        await Expect(Page).ToHaveURLAsync(
            new Regex($"^{Regex.Escape(BaseUrl)}/empresa/inicio/?$"));

        var profileResponse = await Page.GotoAsync($"{BaseUrl}/empresa/perfil");
        Assert.NotNull(profileResponse);
        Assert.Equal(200, profileResponse.Status);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Perfil de la empresa" }))
            .ToBeVisibleAsync();

        var showcaseResponse = await Page.GotoAsync($"{BaseUrl}/empresa/vitrina");
        Assert.NotNull(showcaseResponse);
        Assert.Equal(200, showcaseResponse.Status);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Vitrina de talentos" }))
            .ToBeVisibleAsync();

        var requestsResponse = await Page.GotoAsync($"{BaseUrl}/empresa/solicitudes");
        Assert.NotNull(requestsResponse);
        Assert.Equal(200, requestsResponse.Status);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Solicitudes" }))
            .ToBeVisibleAsync();
    }

    private async Task LoginAsync(string emailEnvironmentVariable)
    {
        var email = GetRequiredEnvironmentVariable(emailEnvironmentVariable);
        var password = GetRequiredEnvironmentVariable("PROVIEMPLEA_QA_PASSWORD");
        var response = await Page.GotoAsync($"{BaseUrl}/login");

        Assert.NotNull(response);
        Assert.True(response.Ok, $"La página de login respondió HTTP {response.Status}.");
        await Page.Locator("#Input_Correo").FillAsync(email);
        await Page.Locator("#Input_Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Ingresar" }).ClickAsync();
    }

    private static string GetRequiredEnvironmentVariable(string name) =>
        Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException($"Falta la variable de entorno {name} para ejecutar el flujo autenticado.");
}
