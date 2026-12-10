using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Time.Testing;
using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.IntegrationTests.Tests.Auth;

public sealed class RefreshTokenExpirationTests : IClassFixture<RefreshTokenExpirationFixture>, IDisposable
{
    private readonly RefreshTokenExpirationFixture _fixture;
    private readonly HttpClient _client;

    public RefreshTokenExpirationTests(RefreshTokenExpirationFixture fixture)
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

        _fixture.Clock.Advance(tokens.RefreshTokenExpiresAtUtc - _fixture.Clock.GetUtcNow() + TimeSpan.FromSeconds(1));

        var refreshResponse = await _client.PostAsJsonAsync(
            "/api/auth/refresh-token",
            new RefreshTokenRequest(tokens.RefreshToken));

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }
}

public sealed class RefreshTokenExpirationFixture : IAsyncLifetime
{
    public FakeTimeProvider Clock { get; } = new(DateTimeOffset.UtcNow);
    public CustomWebApplicationFactory Factory { get; }

    public RefreshTokenExpirationFixture()
    {
        Factory = new CustomWebApplicationFactory { Clock = Clock };
    }

    public Task InitializeAsync() => Factory.InitializeAsync();

    public Task DisposeAsync() => ((IAsyncLifetime)Factory).DisposeAsync();
}
