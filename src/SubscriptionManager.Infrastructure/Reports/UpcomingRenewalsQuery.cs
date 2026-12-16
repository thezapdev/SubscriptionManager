using Dapper;
using SubscriptionManager.Application.Reports.DTOs;
using SubscriptionManager.Application.Reports.Interfaces;
using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.Infrastructure.Queries;

public class UpcomingRenewalsQuery(ISqlConnectionFactory connectionFactory) : IUpcomingRenewalsQuery
{
    public async Task<UpcomingRenewalDto> GetAsync(
        Guid userId,
        DateTime monthDate,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToDateTime(TimeOnly.MinValue);
        var startOfNextMonth = new DateOnly(monthDate.Year, monthDate.Month, 1)
            .AddMonths(1)
            .ToDateTime(TimeOnly.MinValue);

        const string sql = """
                           SELECT COUNT(*) AS UpcomingSubscriptionsCount
                           FROM [Subscriptions]
                           WHERE [UserId] = @UserId
                             AND [Status] = @ActiveStatus
                             AND [NextPaymentDate] >= @Today
                             AND [NextPaymentDate] < @StartOfNextMonth;
                           """;

        using var connection = connectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new
            {
                UserId = userId,
                ActiveStatus = (int)SubscriptionStatus.Active,
                Today = today,
                StartOfNextMonth = startOfNextMonth
            },
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<UpcomingRenewalDto>(command);
    }
}
