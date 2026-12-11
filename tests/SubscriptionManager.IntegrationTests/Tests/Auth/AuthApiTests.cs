using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public sealed class AuthApiTests : IDisposable
{
    private readonly HttpClient _client;

    public AuthApiTests(IntegrationTestFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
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

    [Fact]
    public async Task Register_WithValidData_ReturnsTokens()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";
        
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",new RegisterRequest(email, password));
        
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        
        var tokens = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        
        Assert.NotNull(tokens);
        Assert.NotEqual(tokens.AccessToken, tokens.RefreshToken);
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsConflict()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";
        
        var firstRegisterResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",new RegisterRequest(email, password));
        
        Assert.Equal(HttpStatusCode.OK, firstRegisterResponse.StatusCode);
        
        var secondRegisterResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",new RegisterRequest(email, password));
        
        Assert.Equal(HttpStatusCode.Conflict, secondRegisterResponse.StatusCode);
        
    }

    [Fact]
    public async Task Register_WithInvalidData_ReturnsBadRequest()
    {
        var email = "invalid-email";
        const string password = "1234";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.BadRequest, registerResponse.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ReturnsBadRequest()
    {
        var email = "invalid-email";
        const string password = "Strong-test-password-123!";
        
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.BadRequest, registerResponse.StatusCode);
    }

    [Fact]
    public async Task Register_WithWeakPassword_ReturnsBadRequest()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "test123";
        
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.BadRequest, registerResponse.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokens()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";
        
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",new RegisterRequest(email, password));
        
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",new LoginRequest(email, password));
        
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        
        var tokens =  await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(tokens);
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));

    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";
        
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",new RegisterRequest(email, password));
        
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",new LoginRequest(email, "test123"));
        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);        
        
    }

    [Fact]
    public async Task Login_WhenUserDoesNotExist_ReturnsUnauthorized()
    {
        var request = new LoginRequest($"nonexistent_{Guid.NewGuid()}@example.com", "test123");
        
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", request);
        
        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_WithValidToken_ReturnsNewTokens()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        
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
        Assert.False(string.IsNullOrWhiteSpace(refreshedTokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(refreshedTokens.RefreshToken));

        Assert.NotEqual(loginTokens.RefreshToken, refreshedTokens.RefreshToken);
    }
    [Fact]
    public async Task RefreshToken_WithInvalidToken_ReturnsUnauthorized()
    {
        var refreshResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest("invalid-refresh-token"));

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_WhenOriginalTokenIsReusedAfterRotation_ReturnsUnauthorized()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var tokens = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(tokens);

        var firstRefreshResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(tokens.RefreshToken));
        Assert.Equal(HttpStatusCode.OK, firstRefreshResponse.StatusCode);

        var reuseResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(tokens.RefreshToken));

        Assert.Equal(HttpStatusCode.Unauthorized, reuseResponse.StatusCode);
    }

    [Fact]
    public async Task Logout_WithValidAccessToken_ReturnsNoContent()
    {
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        const string password = "Strong-test-password-123!";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, password));

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();

        Assert.NotNull(tokens);
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        var logoutResponse = await _client.PostAsJsonAsync(
            "/api/auth/logout",
            new RefreshTokenRequest(tokens.RefreshToken));

        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        var refreshResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(tokens.RefreshToken));

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.GetAsync("api/Subscriptions/all");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
