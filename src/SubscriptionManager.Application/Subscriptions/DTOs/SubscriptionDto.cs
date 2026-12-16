using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.Application.Subscriptions.DTOs;

public record SubscriptionDto
{
    /// <summary>Unique identifier of the subscription.</summary>
    public Guid Id { get; init; }
    /// <summary>Display name of the subscription.</summary>
    public required string Name { get; init; }
    /// <summary>Subscription price in the selected currency.</summary>
    public decimal Price { get; init; }
    /// <summary>Three-letter currency code.</summary>
    public required string Currency { get; init; }
    /// <summary>Billing interval.</summary>
    public BillingCycle BillingCycle { get; init; }
    /// <summary>Next payment date in ISO 8601 date format.</summary>
    public DateOnly? NextPaymentDate { get; init; }
    /// <summary>Current subscription state.</summary>
    public SubscriptionStatus Status { get; init; }
}
