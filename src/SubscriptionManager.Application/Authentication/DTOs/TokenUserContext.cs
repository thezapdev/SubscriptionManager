namespace SubscriptionManager.Application.Authentication.DTOs;

public record TokenUserContext(Guid UserId, string Email,string Role);