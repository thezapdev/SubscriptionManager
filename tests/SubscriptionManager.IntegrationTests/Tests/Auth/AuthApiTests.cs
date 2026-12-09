using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.IntegrationTests;

public sealed class AuthApiTests : IClassFixture<CustomWebApplicationFactory>, IDisposable
{
    private readonly HttpClient _client;

    public AuthApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    public void Dispose() => _client.Dispose();

    [Fact]
    public async Task RegisterLoginRefreshAndLogout_WorkThroughHttpApi()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        var registeredTokens = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(registeredTokens);
        Assert.False(string.IsNullOrWhiteSpace(registeredTokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(registeredTokens.RefreshToken));

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, password));

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var loginTokens = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(loginTokens);

        var refreshResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(loginTokens.RefreshToken));

        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
        var refreshedTokens = await refreshResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(refreshedTokens);
        Assert.NotEqual(loginTokens.RefreshToken, refreshedTokens.RefreshToken);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", refreshedTokens.AccessToken);
        var logoutResponse = await _client.PostAsJsonAsync(
            "/api/auth/logout",
            new RefreshTokenRequest(refreshedTokens.RefreshToken));

        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        var revokedTokenResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(refreshedTokens.RefreshToken));

        Assert.Equal(HttpStatusCode.Unauthorized, revokedTokenResponse.StatusCode);
    }
}
