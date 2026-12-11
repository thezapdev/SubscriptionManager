using System;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    [HttpGet("{id:guid}", Name = "GetSubscriptionById") ]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _subscriptionService.GetSubscriptionByIdAsync(GetAuthenticatedUserId(), id);
        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _subscriptionService.GetAllSubscriptionsAsync(GetAuthenticatedUserId());
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubscription([FromBody] CreateSubscriptionDto dto)
    {
        var result = await _subscriptionService.AddSubscriptionAsync(GetAuthenticatedUserId(), dto);
        return Ok(result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelSubscription(Guid id)
    {
        await _subscriptionService.CancelSubscriptionAsync(GetAuthenticatedUserId(), id);
        return Ok(); 
    }

    [HttpPost("{id:guid}/renew")]
    public async Task<IActionResult> RenewSubscription(Guid id)
    {
        await _subscriptionService.RenewSubscriptionAsync(GetAuthenticatedUserId(), id);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteSubscription(Guid id)
    {
        await _subscriptionService.DeleteSubscriptionAsync(GetAuthenticatedUserId(), id);
        return NoContent(); 
    }
    [HttpPost("{id:guid}/resume")]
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
            throw new UnauthorizedAccessException("The authenticated token has no valid user id.");
        }

        return userId;
    }

}
