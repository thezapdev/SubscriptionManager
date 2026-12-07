using SubscriptionManager.Application.Reports.DTOs;

namespace SubscriptionManager.Application.Reports.Interfaces;

public interface IDashboardSummaryQuery
{
    Task<DashboardSummaryDto> GetSummaryAsync(Guid userId,DateOnly monthDate,CancellationToken cancellationToken = default);
}