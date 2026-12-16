using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Subscriptions.DTOs;
using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.IntegrationTests.Tests.Subscriptions;

[Collection(IntegrationTestCollection.Name)]
public sealed class SubscriptionsApiTests
{
    private static readonly JsonSerializerOptions ApiJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly CustomWebApplicationFactory _factory;

    public SubscriptionsApiTests(IntegrationTestFixture fixture)
    {
        _factory = fixture.Factory;
    }

    [Fact]
    public async Task SubscriptionEndpoints_OnlyExposeTheAuthenticatedUsersData()
    {
        using var ownerClient = await CreateAuthenticatedClientAsync();
        using var otherClient = await CreateAuthenticatedClientAsync();

        var createResponse = await ownerClient.PostAsJsonAsync(
            "/api/subscriptions",
            CreateSubscriptionRequest());

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var subscription = await createResponse.Content.ReadFromJsonAsync<SubscriptionDto>(ApiJsonOptions);
        Assert.NotNull(subscription);

        var ownerGetResponse = await ownerClient.GetAsync($"/api/subscriptions/{subscription.Id}");
        Assert.Equal(HttpStatusCode.OK, ownerGetResponse.StatusCode);

        var ownerListResponse = await ownerClient.GetAsync("/api/subscriptions/all");
        var ownerSubscriptions = await ownerListResponse.Content.ReadFromJsonAsync<List<SubscriptionDto>>(ApiJsonOptions);
        Assert.Equal(HttpStatusCode.OK, ownerListResponse.StatusCode);
        Assert.NotNull(ownerSubscriptions);
        Assert.Contains(ownerSubscriptions, item => item.Id == subscription.Id);

        var otherGetResponse = await otherClient.GetAsync($"/api/subscriptions/{subscription.Id}");
        Assert.Equal(HttpStatusCode.NotFound, otherGetResponse.StatusCode);

        var otherListResponse = await otherClient.GetAsync("/api/subscriptions/all");
        Assert.Equal(HttpStatusCode.OK, otherListResponse.StatusCode);
        var otherSubscriptions = await otherListResponse.Content.ReadFromJsonAsync<List<SubscriptionDto>>(ApiJsonOptions);
        Assert.NotNull(otherSubscriptions);
        Assert.Empty(otherSubscriptions);

        var otherCancelResponse = await otherClient.PostAsync(
            $"/api/subscriptions/{subscription.Id}/cancel",
            content: null);
        Assert.Equal(HttpStatusCode.NotFound, otherCancelResponse.StatusCode);

        var otherRenewResponse = await otherClient.PostAsync(
            $"/api/subscriptions/{subscription.Id}/renew",
            content: null);
        var otherResumeResponse = await otherClient.PostAsJsonAsync(
            $"/api/subscriptions/{subscription.Id}/resume",
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        var otherDeleteResponse = await otherClient.DeleteAsync($"/api/subscriptions/{subscription.Id}");
        Assert.Equal(HttpStatusCode.NotFound, otherRenewResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherResumeResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDeleteResponse.StatusCode);

        var ownerCancelResponse = await ownerClient.PostAsync(
            $"/api/subscriptions/{subscription.Id}/cancel",
            content: null);
        Assert.Equal(HttpStatusCode.NoContent, ownerCancelResponse.StatusCode);
    }

    [Fact]
    public async Task CancelSubscription_WhenAlreadyCancelled_ReturnsConflict()
    {
        using var ownerClient = await CreateAuthenticatedClientAsync();
        var createResponse = await ownerClient.PostAsJsonAsync(
            "/api/subscriptions",
            CreateSubscriptionRequest());

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var subscription = await createResponse.Content.ReadFromJsonAsync<SubscriptionDto>(ApiJsonOptions);
        Assert.NotNull(subscription);

        var firstCancelResponse = await ownerClient.PostAsync(
            $"/api/subscriptions/{subscription.Id}/cancel",
            content: null);
        var secondCancelResponse = await ownerClient.PostAsync(
            $"/api/subscriptions/{subscription.Id}/cancel",
            content: null);

        Assert.Equal(HttpStatusCode.NoContent, firstCancelResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondCancelResponse.StatusCode);
    }

    [Fact]
    public async Task GetAndCancelSubscription_WhenIdDoesNotExist_ReturnNotFound()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var missingId = Guid.NewGuid();

        var getResponse = await client.GetAsync($"/api/subscriptions/{missingId}");
        var cancelResponse = await client.PostAsync(
            $"/api/subscriptions/{missingId}/cancel",
            content: null);

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancelResponse.StatusCode);
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = _factory.CreateClient();
        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest($"subscriptions-{Guid.NewGuid():N}@example.com", "Strong-test-password-123!"));

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        var tokens = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(tokens);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        return client;
    }

    private static CreateSubscriptionDto CreateSubscriptionRequest() => new()
    {
        Name = "Integration subscription",
        Price = 12.50m,
        Currency = "PLN",
        BillingCycle = BillingCycle.Monthly,
        StartDate = DateOnly.FromDateTime(DateTime.UtcNow)
    };
}
