using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.Application.Subscriptions.DTOs;

public record CreateSubscriptionDto
{
    /// <summary>Display name of the subscription.</summary>
    public required string Name { get; init; }
    /// <summary>Subscription price in the selected currency.</summary>
    public required decimal Price { get; init; }
    /// <summary>Billing interval.</summary>
    public required BillingCycle BillingCycle { get; init; }
    /// <summary>Initial payment date in ISO 8601 date format (yyyy-MM-dd).</summary>
    public required DateOnly StartDate { get; init; }
    /// <summary>Three-letter currency code, currently PLN, EUR, or USD.</summary>
    public required string Currency { get; init; }
}
