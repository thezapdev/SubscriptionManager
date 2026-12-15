using MediatR;
using Microsoft.AspNetCore.Mvc;
using SubscriptionManager.Application.Reports.DTOs;
using SubscriptionManager.Infrastructure.Queries;

namespace SubscriptionManager.API.Controllers;

public class ReportsController  : ControllerBase
{
    private readonly ISender _sender;

    public ReportsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Returns the monthly spend and active subscription count for a user.</summary>
    [HttpGet("dashboard-summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboardSummary([FromQuery] DashboardSummaryQueries queries,CancellationToken cancellationToken)
    {
        var result = await _sender.Send(queries, cancellationToken);
        return Ok(result);
    }

    /// <summary>Returns the number of upcoming subscription renewals for a user.</summary>
    [HttpGet("upcoming-renewals")]
    [ProducesResponseType(typeof(UpcomingRenewalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UpcomingRenewalDto>> GetUpcomingRenewals(
        [FromQuery] UpcomingRenewalsQuery upcomingRenewalsQuery, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(upcomingRenewalsQuery, cancellationToken);
        return Ok(result);
    }

    
}
