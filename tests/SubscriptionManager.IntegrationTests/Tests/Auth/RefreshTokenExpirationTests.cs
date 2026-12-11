using System.Net;
using System.Net.Http.Json;
using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.IntegrationTests.Tests.Auth;

[Collection(IntegrationTestCollection.Name)]
public sealed class RefreshTokenExpirationTests : IDisposable
{
    private readonly IntegrationTestFixture _fixture;
    private readonly HttpClient _client;

    public RefreshTokenExpirationTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Factory.CreateClient();
    }

    public void Dispose() => _client.Dispose();

    [Fact]
    public async Task RefreshToken_WithExpiredToken_ReturnsUnauthorized()
    {
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest($"expired-{Guid.NewGuid():N}@example.com", "Strong-test-password-123!"));

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        var tokens = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(tokens);

        var currentTime = _fixture.Clock.GetUtcNow();
        _fixture.Clock.Advance(tokens.RefreshTokenExpiresAtUtc - currentTime + TimeSpan.FromSeconds(1));

        var refreshResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(tokens.RefreshToken));

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }
}
