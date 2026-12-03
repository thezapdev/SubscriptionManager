using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest refreshToken, CancellationToken cancellationToken = default);
    Task LogoutAsync(RefreshTokenRequest refreshToken, CancellationToken cancellationToken = default);
}
