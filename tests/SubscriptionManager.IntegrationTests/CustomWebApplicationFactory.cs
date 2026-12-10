using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Infrastructure;
using SubscriptionManager.Infrastructure.BackgroundJobs;
using SubscriptionManager.Infrastructure.Persistence;
using Testcontainers.MsSql;

namespace SubscriptionManager.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .WithPassword("Your_password123!")
        .Build();

    public TimeProvider Clock { get; set; } = TimeProvider.System;

    public string ConnectionString => _dbContainer.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _dbContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = ConnectionString,
                ["Authentication:Jwt:SigningKey"] = "integration-test-signing-key-at-least-32-characters-long",
                ["Authentication:Jwt:Issuer"] = "SubscriptionManager",
                ["Authentication:Jwt:Audience"] = "SubscriptionManager.Client",
                ["Authentication:Jwt:AccessTokenMinutes"] = "15"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton(Clock);

            services.RemoveAll<ISqlConnectionFactory>();
            services.AddSingleton<ISqlConnectionFactory>(_ => new SqlConnectionFactory(ConnectionString));

            var renewalWorker = services.FirstOrDefault(descriptor =>
                descriptor.ServiceType == typeof(IHostedService) &&
                descriptor.ImplementationType == typeof(SubscriptionRenewalBackgroundService));

            if (renewalWorker is not null)
            {
                services.Remove(renewalWorker);
            }
        });
    }
}
