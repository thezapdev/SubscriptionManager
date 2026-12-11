using SubscriptionManager.Application.Subscriptions.DTOs;
using SubscriptionManager.Domain.Entities;

namespace SubscriptionManager.Application.Interfaces;

public interface ISubscriptionService
{ 
    Task<SubscriptionDto> AddSubscriptionAsync(Guid userId, CreateSubscriptionDto subscription, CancellationToken cancellationToken = default);
    Task<SubscriptionDto> GetSubscriptionByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<SubscriptionDto>> GetAllSubscriptionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task DeleteSubscriptionAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task ResumeSubscriptionAsync(Guid userId, Guid id, DateOnly dateOnly, CancellationToken cancellationToken = default);
    Task CancelSubscriptionAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task RenewSubscriptionAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<int> RenewExpiredSubscriptionsAsync(CancellationToken cancellationToken = default);
}
