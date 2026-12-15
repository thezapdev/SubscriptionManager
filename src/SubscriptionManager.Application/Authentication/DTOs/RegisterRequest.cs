namespace SubscriptionManager.Application.Authentication.DTOs;

/// <param name="Email">Email address for the new account.</param>
/// <param name="Password">Password meeting the account password policy.</param>
public sealed record RegisterRequest(string Email, string Password);
