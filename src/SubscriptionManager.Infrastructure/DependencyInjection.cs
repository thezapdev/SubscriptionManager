using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Application.Authentication.Services;
using SubscriptionManager.Application.Reports.Interfaces;
using SubscriptionManager.Infrastructure.BackgroundJobs;
using SubscriptionManager.Infrastructure.Security;
using SubscriptionManager.Infrastructure.Persistence;
using SubscriptionManager.Infrastructure.Repositories;
using SubscriptionManager.Infrastructure.Queries;

namespace SubscriptionManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var connectionString = serviceProvider
                .GetRequiredService<IConfiguration>()
                .GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' is empty or missing. Set ConnectionStrings__DefaultConnection or a development user secret.");
            }

            options.UseSqlServer(connectionString);
        });
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IDashboardSummaryQuery, DashboardSummaryQueries>();
        services.AddScoped<IUpcomingRenewalsQuery, UpcomingRenewalsQuery>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork>(serviceProvider =>
            serviceProvider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddHostedService<SubscriptionRenewalBackgroundService>();
        services.AddSingleton<TimeProvider>(TimeProvider.System);

        
        return services;
    }
}
