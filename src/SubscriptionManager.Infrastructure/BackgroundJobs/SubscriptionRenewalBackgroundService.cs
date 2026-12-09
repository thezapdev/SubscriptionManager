using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SubscriptionManager.Application.Interfaces;

namespace SubscriptionManager.Infrastructure.BackgroundJobs;

public class SubscriptionRenewalBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SubscriptionRenewalBackgroundService> _logger;
    private readonly TimeProvider _timeProvider;

    public SubscriptionRenewalBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<SubscriptionRenewalBackgroundService> logger,
        TimeProvider timeProvider)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _timeProvider = timeProvider;
    }
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var subscriptionservice = scope.ServiceProvider.GetRequiredService<ISubscriptionService>();
                var count = await subscriptionservice.RenewExpiredSubscriptionsAsync(stoppingToken);

                _logger.LogInformation(
                    "Daily subscription renewal completed. Renewed {RenewedCount} subscriptions.",
                    count);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"An error occured while executing the background job");
            }
            await Task.Delay(TimeSpan.FromDays(1), _timeProvider, stoppingToken);
        }
    }
}
