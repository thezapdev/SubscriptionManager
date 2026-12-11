using Microsoft.EntityFrameworkCore;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.Entities;
using SubscriptionManager.Domain.Enums;
using SubscriptionManager.Infrastructure.Persistence;

namespace SubscriptionManager.Infrastructure.Repositories;

public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly ApplicationDbContext _context;
    public SubscriptionRepository(ApplicationDbContext context)
    {
       _context = context;
    }

    public async Task AddSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        await _context.Subscriptions.AddAsync(subscription,cancellationToken);
    }

    public async Task<Subscription?> GetSubscriptionByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Subscriptions.FirstOrDefaultAsync(
            subscription => subscription.UserId == userId && subscription.Id == id,
            cancellationToken);
    }

    public async Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Subscriptions
            .AsNoTracking()
            .Where(subscription => subscription.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        _context.Subscriptions.Remove(subscription);
    }
    public async Task<List<Subscription>> GetSubscriptionsDueForRenewalAsync(DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return await _context.Subscriptions.Where(s => s.Status == SubscriptionStatus.Active && s.NextPaymentDate <= date).ToListAsync(cancellationToken);
    }
}
