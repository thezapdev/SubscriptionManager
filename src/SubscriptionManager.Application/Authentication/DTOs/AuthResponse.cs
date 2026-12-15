namespace SubscriptionManager.Application.Authentication.DTOs;

/// <param name="AccessToken">JWT access token sent as a Bearer token to protected endpoints.</param>
/// <param name="RefreshToken">Opaque refresh token used to obtain a new token pair.</param>
/// <param name="AccessTokenExpiresAtUtc">UTC expiration time of the access token.</param>
/// <param name="RefreshTokenExpiresAtUtc">UTC expiration time of the refresh token.</param>
public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc);
