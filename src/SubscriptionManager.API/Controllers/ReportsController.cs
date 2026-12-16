using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionManager.API.Middleware;
using SubscriptionManager.Application.Reports.DTOs;
using SubscriptionManager.Application.Reports.Interfaces;

namespace SubscriptionManager.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class ReportsController : ControllerBase
{
    private readonly IDashboardSummaryQuery _dashboardSummaryQuery;
    private readonly IUpcomingRenewalsQuery _upcomingRenewalsQuery;

    public ReportsController(
        IDashboardSummaryQuery dashboardSummaryQuery,
        IUpcomingRenewalsQuery upcomingRenewalsQuery)
    {
        _dashboardSummaryQuery = dashboardSummaryQuery;
        _upcomingRenewalsQuery = upcomingRenewalsQuery;
    }

    /// <summary>Returns the current monthly spend estimate and active subscription count for the authenticated user.</summary>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    [HttpGet("dashboard-summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboardSummary(
        CancellationToken cancellationToken)
    {
        var result = await _dashboardSummaryQuery.GetSummaryAsync(
            GetAuthenticatedUserId(),
            cancellationToken);

        return Ok(result);
    }

    /// <summary>Returns the count of upcoming renewals for the authenticated user and selected month.</summary>
    /// <param name="monthDate">Optional month selector in ISO 8601 date format (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    [HttpGet("upcoming-renewals")]
    [ProducesResponseType(typeof(UpcomingRenewalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UpcomingRenewalDto>> GetUpcomingRenewals(
        [FromQuery] DateOnly? monthDate,
        CancellationToken cancellationToken)
    {
        var reportMonth = monthDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _upcomingRenewalsQuery.GetAsync(
            GetAuthenticatedUserId(),
            reportMonth.ToDateTime(TimeOnly.MinValue),
            cancellationToken);

        return Ok(result);
    }

    private Guid GetAuthenticatedUserId()
    {
        var userIdClaim = User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedException("The authenticated token has no valid user id.");
        }

        return userId;
    }
}
