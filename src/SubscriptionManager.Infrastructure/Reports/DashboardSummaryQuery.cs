using Dapper;
using SubscriptionManager.Application.Reports.DTOs;
using SubscriptionManager.Application.Reports.Interfaces;
using SubscriptionManager.Domain.Enums;

namespace SubscriptionManager.Infrastructure.Queries;

public class DashboardSummaryQueries(ISqlConnectionFactory connectionFactory) : IDashboardSummaryQuery
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(
        Guid userId,
        DateOnly monthDate,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           SELECT 
                               ISNULL(SUM(
                                   CASE 
                                       WHEN s.[BillingCycle] = @MonthlyCycle THEN s.[Price]
                                       WHEN s.[BillingCycle] = @YearlyCycle THEN ROUND(s.[Price] / 12.0, 2)
                                       ELSE 0
                                   END
                               ), 0) AS MonthlySpend,
                               u.[PreferredCurrency] AS Currency,
                               COUNT(s.[Id]) AS ActiveSubscriptions
                           FROM [Users] u
                           LEFT JOIN [Subscriptions] s 
                               ON s.[UserId] = u.[Id] 
                               AND s.[Status] = @ActiveStatus
                           WHERE u.[Id] = @UserId
                           GROUP BY u.[PreferredCurrency];
                           """;

        using var connection = connectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new
            {
                UserId = userId,
                ActiveStatus = (int)SubscriptionStatus.Active, 
                MonthlyCycle = (int)BillingCycle.Monthly,
                YearlyCycle = (int)BillingCycle.Yearly
            },
            cancellationToken: cancellationToken
        );

        var result = await connection.QuerySingleOrDefaultAsync<DashboardSummaryDto>(command);

        return result ?? new DashboardSummaryDto(0m, "PLN", 0);
    }
}