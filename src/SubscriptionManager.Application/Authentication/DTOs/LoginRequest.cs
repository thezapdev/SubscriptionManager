namespace SubscriptionManager.Application.Authentication.DTOs;

/// <param name="Email">Email address associated with the account.</param>
/// <param name="Password">Account password.</param>
public sealed record LoginRequest(string Email, string Password);
