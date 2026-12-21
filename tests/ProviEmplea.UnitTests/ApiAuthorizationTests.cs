using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProviEmplea.Web.Configuration;
using Xunit;

namespace ProviEmplea.UnitTests;

public sealed class ApiAuthorizationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ProtectedApiPath = "/api/v1/talento/perfil";
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiAuthorizationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task ProtectedApi_RejectsRequestWithoutToken()
    {
        var response = await _client.GetAsync(ProtectedApiPath);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedApi_RejectsTokenSignedWithAnotherKey()
    {
        var settings = _factory.Services.GetRequiredService<IOptions<JwtSettings>>().Value;
        var foreignKey = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

        var token = CreateToken(foreignKey, settings, DateTime.UtcNow.AddMinutes(10));

        var response = await SendWithBearerAsync(token);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedApi_RejectsExpiredToken()
    {
        var settings = _factory.Services.GetRequiredService<IOptions<JwtSettings>>().Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));

        var token = CreateToken(key, settings, DateTime.UtcNow.AddMinutes(-30));

        var response = await SendWithBearerAsync(token);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedApi_RejectsTokenForAnotherAudience()
    {
        var settings = _factory.Services.GetRequiredService<IOptions<JwtSettings>>().Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));
        var wrongAudience = new JwtSettings
        {
            Issuer = settings.Issuer,
            Audience = "otra-aplicacion",
            SigningKey = settings.SigningKey,
            ExpiresMinutes = settings.ExpiresMinutes
        };

        var token = CreateToken(key, wrongAudience, DateTime.UtcNow.AddMinutes(10));

        var response = await SendWithBearerAsync(token);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedApi_RejectsMalformedToken()
    {
        var response = await SendWithBearerAsync("no-es-un-jwt");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<HttpResponseMessage> SendWithBearerAsync(string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, ProtectedApiPath);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await _client.SendAsync(request);
    }

    private static string CreateToken(SymmetricSecurityKey key, JwtSettings settings, DateTime expires)
    {
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: new[]
            {
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, "talento"),
                new Claim("id_rol", "2")
            },
            notBefore: expires.AddMinutes(-60),
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}


