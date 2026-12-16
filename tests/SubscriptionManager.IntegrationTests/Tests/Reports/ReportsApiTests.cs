using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Reports.DTOs;
using SubscriptionManager.Application.Subscriptions.DTOs;
using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.IntegrationTests.Tests.Reports;

[Collection(IntegrationTestCollection.Name)]
public sealed class ReportsApiTests
{
    private readonly CustomWebApplicationFactory _factory;

    public ReportsApiTests(IntegrationTestFixture fixture)
    {
        _factory = fixture.Factory;
    }

    [Fact]
    public async Task Reports_WithoutBearerToken_ReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/reports/dashboard-summary");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Reports_ReturnOnlyTheAuthenticatedUsersData()
    {
        using var ownerClient = await CreateAuthenticatedClientAsync();
        using var otherClient = await CreateAuthenticatedClientAsync();

        var createResponse = await ownerClient.PostAsJsonAsync(
            "/api/subscriptions",
            new CreateSubscriptionDto
            {
                Name = "Report subscription",
                Price = 12.50m,
                Currency = "PLN",
                BillingCycle = BillingCycle.Monthly,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow)
            });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var monthDate = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var ownerSummaryResponse = await ownerClient.GetAsync(
            "/api/reports/dashboard-summary");
        var ownerSummary = await ownerSummaryResponse.Content.ReadFromJsonAsync<DashboardSummaryDto>();

        var otherSummaryResponse = await otherClient.GetAsync(
            "/api/reports/dashboard-summary");
        var otherSummary = await otherSummaryResponse.Content.ReadFromJsonAsync<DashboardSummaryDto>();

        var ownerRenewalsResponse = await ownerClient.GetAsync(
            $"/api/reports/upcoming-renewals?monthDate={monthDate}");
        var ownerRenewals = await ownerRenewalsResponse.Content.ReadFromJsonAsync<UpcomingRenewalDto>();

        var otherRenewalsResponse = await otherClient.GetAsync(
            $"/api/reports/upcoming-renewals?monthDate={monthDate}");
        var otherRenewals = await otherRenewalsResponse.Content.ReadFromJsonAsync<UpcomingRenewalDto>();

        Assert.True(ownerSummaryResponse.IsSuccessStatusCode, await ownerSummaryResponse.Content.ReadAsStringAsync());
        Assert.NotNull(ownerSummary);
        Assert.Equal(1, ownerSummary.ActiveSubscriptions);
        Assert.Equal(12.50m, ownerSummary.MonthlySpend);

        Assert.Equal(HttpStatusCode.OK, otherSummaryResponse.StatusCode);
        Assert.NotNull(otherSummary);
        Assert.Equal(0, otherSummary.ActiveSubscriptions);
        Assert.Equal(0m, otherSummary.MonthlySpend);

        Assert.Equal(HttpStatusCode.OK, ownerRenewalsResponse.StatusCode);
        Assert.NotNull(ownerRenewals);
        Assert.Equal(1, ownerRenewals.UpcomingSubscriptionsCount);

        Assert.Equal(HttpStatusCode.OK, otherRenewalsResponse.StatusCode);
        Assert.NotNull(otherRenewals);
        Assert.Equal(0, otherRenewals.UpcomingSubscriptionsCount);
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = _factory.CreateClient();
        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest($"reports-{Guid.NewGuid():N}@example.com", "Strong-test-password-123!"));

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        var tokens = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(tokens);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        return client;
    }
}


