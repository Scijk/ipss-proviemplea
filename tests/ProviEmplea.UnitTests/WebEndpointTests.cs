using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProviEmplea.UnitTests;

public sealed class WebEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public WebEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development")).CreateClient();
    }

    [Fact]
    public async Task Landing_IsPublicAndDescribesService()
    {
        var response = await _client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Conectamos el talento", html);
        Assert.Contains("CV Ciego", html);
    }

    [Fact]
    public async Task TalentProfileApi_RequiresAuthentication()
    {
        var response = await _client.GetAsync("/api/v1/talento/perfil");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UnknownPage_UsesTheNewPublicErrorScreen()
    {
        var response = await _client.GetAsync("/ruta-que-no-existe");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("error-page", html);
        Assert.Contains("404", html);
        Assert.Contains("Volver atrás", html);
        Assert.Contains("site-header", html);
        Assert.Contains("logo-proviemplea.png", html);
    }
}


