using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.Application.Subscriptions.DTOs;

public record CreateSubscriptionDto
{
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required BillingCycle BillingCycle { get; init; }
    public required DateOnly StartDate { get; init; }
    public required string Currency { get; init; }
}