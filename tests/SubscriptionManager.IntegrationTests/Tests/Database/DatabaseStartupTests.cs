using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionManager.Infrastructure.Persistence;

namespace SubscriptionManager.IntegrationTests.Tests.Database;

[Collection(IntegrationTestCollection.Name)]
public class DatabaseStartupTests
{
    private readonly IntegrationTestFixture _fixture;

    public DatabaseStartupTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task DatabaseStartup_ConnectsAndAppliesAllMigrations()
    {
        using var scope = _fixture.Factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Assert.True(await dbContext.Database.CanConnectAsync());
        Assert.Empty(await dbContext.Database.GetPendingMigrationsAsync());
        await dbContext.Subscriptions.AnyAsync();
    }
}
