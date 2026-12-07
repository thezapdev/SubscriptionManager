namespace SubscriptionManager.Application.Reports.DTOs;

public record DashboardSummaryDto(decimal MonthlySpend,string Currency,int ActiveSubscriptions);