using SubscriptionManager.Application.Reports.DTOs;

namespace SubscriptionManager.Application.Reports.Interfaces;

public interface IUpcomingRenewalsQuery
{
    Task<UpcomingRenewalDto> GetAsync(Guid userId, DateTime monthDate, CancellationToken cancellationToken = default);
}