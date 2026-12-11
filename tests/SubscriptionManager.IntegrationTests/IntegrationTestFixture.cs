using Microsoft.Extensions.Time.Testing;

namespace SubscriptionManager.IntegrationTests;

[CollectionDefinition(Name)]
public sealed class IntegrationTestCollection : ICollectionFixture<IntegrationTestFixture>
{
    public const string Name = "SQL Server integration tests";
}

public sealed class IntegrationTestFixture : IAsyncLifetime
{
    public FakeTimeProvider Clock { get; } = new(DateTimeOffset.UtcNow);
    public CustomWebApplicationFactory Factory { get; }

    public IntegrationTestFixture()
    {
        Factory = new CustomWebApplicationFactory { Clock = Clock };
    }

    public Task InitializeAsync() => Factory.InitializeAsync();

    public Task DisposeAsync() => ((IAsyncLifetime)Factory).DisposeAsync();
}
