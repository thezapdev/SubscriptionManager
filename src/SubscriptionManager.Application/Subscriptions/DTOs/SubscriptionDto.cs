using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.Application.Subscriptions.DTOs;

public record SubscriptionDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Price { get; init; }
    public string Currency { get; init; }
    public BillingCycle BillingCycle { get; init; }
    public DateOnly? NextPaymentDate { get; init; }
    public SubscriptionStatus Status { get; init; }
}
