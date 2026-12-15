using System;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionManager.API.Middleware;
using SubscriptionManager.Application.Subscriptions.DTOs;
using SubscriptionManager.Application.Interfaces;

namespace SubscriptionManager.API.Controllers;
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    /// <summary>Returns a subscription owned by the authenticated user.</summary>
    [HttpGet("{id:guid}", Name = "GetSubscriptionById") ]
    [ProducesResponseType(typeof(SubscriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _subscriptionService.GetSubscriptionByIdAsync(GetAuthenticatedUserId(), id);
        return Ok(result);
    }

    /// <summary>Lists subscriptions owned by the authenticated user.</summary>
    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _subscriptionService.GetAllSubscriptionsAsync(GetAuthenticatedUserId());
        return Ok(result);
    }

    /// <summary>Creates a subscription for the authenticated user.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(SubscriptionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateSubscription([FromBody] CreateSubscriptionDto dto)
    {
        var result = await _subscriptionService.AddSubscriptionAsync(GetAuthenticatedUserId(), dto);
        return CreatedAtRoute("GetSubscriptionById", new { id = result.Id }, result);
    }

    /// <summary>Cancels an active subscription owned by the authenticated user.</summary>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelSubscription(Guid id)
    {
        await _subscriptionService.CancelSubscriptionAsync(GetAuthenticatedUserId(), id);
        return NoContent();
        
    }

    /// <summary>Renews an active subscription owned by the authenticated user.</summary>
    [HttpPost("{id:guid}/renew")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RenewSubscription(Guid id)
    {
        await _subscriptionService.RenewSubscriptionAsync(GetAuthenticatedUserId(), id);
        return NoContent();
        
    }

    /// <summary>Deletes a subscription owned by the authenticated user.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSubscription(Guid id)
    {
        await _subscriptionService.DeleteSubscriptionAsync(GetAuthenticatedUserId(), id);
        return NoContent(); 
    }
    /// <summary>Resumes a cancelled subscription owned by the authenticated user.</summary>
    [HttpPost("{id:guid}/resume")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ResumeSubscriptionAsync(Guid id,[FromBody] DateOnly request)
    {
        await _subscriptionService.ResumeSubscriptionAsync(GetAuthenticatedUserId(), id, request);
        return Ok();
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
