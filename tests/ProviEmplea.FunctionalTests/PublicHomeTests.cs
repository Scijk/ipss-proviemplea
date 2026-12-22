using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using System.Text.RegularExpressions;

namespace ProviEmplea.FunctionalTests;

public sealed class PublicHomeTests : PageTest
{
    [Fact]
    public async Task Home_ShowsPrimaryRegistrationActions()
    {
        var baseUrl = Environment.GetEnvironmentVariable("PROVIEMPLEA_BASE_URL")
            ?? "http://localhost:5000";

        var response = await Page.GotoAsync(baseUrl);

        Assert.NotNull(response);
        Assert.True(response.Ok, $"La página respondió HTTP {response.Status}.");
        await Expect(Page).ToHaveTitleAsync(new Regex("^Inicio - ProviEmplea$"));
        await Expect(Page.Locator("h1")).ToContainTextAsync(
            "Conectamos el talento de Providencia");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Crear mi perfil" }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Buscar talento" }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Banner)
                .GetByRole(AriaRole.Link, new() { Name = "Iniciar sesión", Exact = true }))
            .ToBeVisibleAsync();
    }
}
