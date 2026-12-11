using SubscriptionManager.Domain.Entities;

namespace SubscriptionManager.Application.Interfaces;

public interface ISubscriptionRepository 
{
    Task AddSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task<Subscription?> GetSubscriptionByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task DeleteSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task<List<Subscription>> GetSubscriptionsDueForRenewalAsync(DateOnly renewalDate, CancellationToken cancellationToken = default);
}
