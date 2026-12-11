using FluentValidation;
using Microsoft.Extensions.Logging;
using SubscriptionManager.Application.Subscriptions.DTOs;
using SubscriptionManager.Application.Exceptions;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.Entities;
using SubscriptionManager.Domain.Exceptions;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace SubscriptionManager.Application.Subscriptions.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IValidator<CreateSubscriptionDto> _validator;
    private readonly ISubscriptionRepository _subscriptionrepository;
    private readonly ILogger<SubscriptionService> _logger;
    private readonly TimeProvider _timeProvider;
    public SubscriptionService(ISubscriptionRepository subscriptionrepository,IValidator<CreateSubscriptionDto> validator,TimeProvider timeProvider,ILogger<SubscriptionService> logger)
    {
        _validator = validator;
        _timeProvider = timeProvider;
        _logger = logger;
        _subscriptionrepository = subscriptionrepository;
    }
    public async Task<SubscriptionDto> AddSubscriptionAsync(
        Guid userId,
        CreateSubscriptionDto subscription,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(
            subscription,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new FluentValidation.ValidationException(validationResult.Errors);
        }

        var currency = Currency.FromCode(subscription.Currency);

        var entity = new Subscription(
            subscription.Name,
            subscription.Price,
            subscription.BillingCycle,
            subscription.StartDate,
            currency,
            userId);

        await _subscriptionrepository.AddSubscriptionAsync(entity, cancellationToken);
        await _subscriptionrepository.SaveChangesAsync(cancellationToken);

        return new SubscriptionDto()
        {
            Id = entity.Id,
            Name = entity.Name,
            Price = entity.Price,
            BillingCycle = entity.BillingCycle,
            NextPaymentDate = entity.NextPaymentDate,
            Status = entity.Status,
            Currency = entity.Currency.Code
        };
    }

    public async Task<SubscriptionDto> GetSubscriptionByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
       var subscription = await _subscriptionrepository.GetSubscriptionByIdAsync(userId, id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException(nameof(Subscription), id);
        }
        
        return MapToDto(subscription);
    }

    public async Task<IEnumerable<SubscriptionDto>> GetAllSubscriptionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
       var subscriptions  = await _subscriptionrepository.GetAllSubscriptionsAsync(userId, cancellationToken);
       return subscriptions.Select(MapToDto).ToList();
    }

    public async Task DeleteSubscriptionAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionrepository.GetSubscriptionByIdAsync(userId, id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException(nameof(Subscription), id);
        }
        await _subscriptionrepository.DeleteSubscriptionAsync(subscription, cancellationToken);
        await _subscriptionrepository.SaveChangesAsync(cancellationToken);
        

    }

    public async Task ResumeSubscriptionAsync(Guid userId, Guid id, DateOnly dateOnly, CancellationToken cancellationToken = default)
    {
        if (dateOnly < DateOnly.FromDateTime(DateTime.Today.AddDays(-30)))
        {
            throw new ValidationException("Resume date cannot be too far in the past.");
        }
        var subscription = await _subscriptionrepository.GetSubscriptionByIdAsync(userId, id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException(nameof(Subscription), id);
        }   
        subscription.Resume(dateOnly);
        await _subscriptionrepository.SaveChangesAsync(cancellationToken);
    }

    public async Task CancelSubscriptionAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionrepository.GetSubscriptionByIdAsync(userId, id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException(nameof(Subscription), id);
        }
        subscription.Cancel();
        await _subscriptionrepository.SaveChangesAsync(cancellationToken);
    }

    public async Task RenewSubscriptionAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionrepository.GetSubscriptionByIdAsync(userId, id, cancellationToken);

        if (subscription is null)
        {
            throw new NotFoundException(nameof(Subscription), id);

        }
        subscription.Renew();
        await _subscriptionrepository.SaveChangesAsync(cancellationToken); 
    }
    
    public async Task<int> RenewExpiredSubscriptionsAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(
            _timeProvider.GetUtcNow().UtcDateTime);

        var subscriptions = await _subscriptionrepository
            .GetSubscriptionsDueForRenewalAsync(today, cancellationToken);

        var renewedCount = 0;

        foreach (var subscription in subscriptions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                subscription.Renew();
                renewedCount++;
            }
            catch (InvalidSubscriptionStateException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Cannot renew subscription {SubscriptionId}.",
                    subscription.Id);
            }
        }

        if (renewedCount > 0)
        {
            await _subscriptionrepository.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Subscription renewal completed. Renewed: {RenewedCount}, Found: {FoundCount}", renewedCount, subscriptions.Count);
        return renewedCount;
    }

    private static SubscriptionDto MapToDto(Subscription subscription)
    {
        return new SubscriptionDto()
        {
            Id = subscription.Id,
            Name = subscription.Name,
            Price = subscription.Price,
            Currency = subscription.Currency.Code,
            BillingCycle = subscription.BillingCycle,
            NextPaymentDate = subscription.NextPaymentDate,
            Status = subscription.Status
        };
    }
}
