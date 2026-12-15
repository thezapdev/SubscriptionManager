namespace SubscriptionManager.Application.Authentication.DTOs;

/// <param name="RefreshToken">Refresh token returned by registration, login, or a previous refresh request.</param>
public record RefreshTokenRequest(string RefreshToken);
