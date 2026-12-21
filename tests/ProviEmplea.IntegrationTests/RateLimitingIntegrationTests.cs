using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ProviEmplea.Web.Contracts.Auth;

namespace ProviEmplea.IntegrationTests;

public sealed class RateLimitingIntegrationTests(OracleApplicationFactory factory)
    : IClassFixture<OracleApplicationFactory>
{
    [Fact]
    public async Task Policies_LimitLoginAndAnonymousWritesWhileSeparatingAuthenticatedUsers()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var anonymous = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var admin = await factory.CreateAuthenticatedClientAsync("admin", cancellationToken);
        using var advisor = await factory.CreateAuthenticatedClientAsync("asesor", cancellationToken);

        await AssertTenPermitsThenRejectsAsync(
            anonymous,
            "/api/v1/auth/register/talento",
            new { },
            HttpStatusCode.BadRequest,
            cancellationToken);
        await AssertTenPermitsThenRejectsAsync(
            admin,
            "/api/v1/auth/register/talento",
            new { },
            HttpStatusCode.BadRequest,
            cancellationToken);
        await AssertTenPermitsThenRejectsAsync(
            advisor,
            "/api/v1/auth/register/talento",
            new { },
            HttpStatusCode.BadRequest,
            cancellationToken);
        await AssertTenPermitsThenRejectsAsync(
            anonymous,
            "/api/v1/auth/login",
            new LoginRequest
            {
                Correo = $"qa.rate-limit.{Guid.NewGuid():N}@example.invalid",
                Password = "CredencialInexistente2026!"
            },
            HttpStatusCode.Unauthorized,
            cancellationToken);
    }

    private static async Task AssertTenPermitsThenRejectsAsync(
        HttpClient client,
        string path,
        object body,
        HttpStatusCode permittedStatus,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            using var permitted = await client.PostAsJsonAsync(path, body, cancellationToken);
            Assert.Equal(permittedStatus, permitted.StatusCode);
        }

        using var rejected = await client.PostAsJsonAsync(path, body, cancellationToken);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
    }
}
