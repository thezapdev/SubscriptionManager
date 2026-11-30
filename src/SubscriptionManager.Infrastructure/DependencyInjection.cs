using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Infrastructure.Security;
using SubscriptionManager.Infrastructure.Persistence;
using SubscriptionManager.Infrastructure.Repositories;

namespace SubscriptionManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        return services;
    }
}