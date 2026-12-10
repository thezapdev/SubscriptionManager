using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Exceptions;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.Entities;
using SubscriptionManager.Domain.ValueObjects;

namespace SubscriptionManager.Application.Authentication.Services;

public sealed class AuthService : IAuthService
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(30);
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly TimeProvider _timeProvider;

    public AuthService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IValidator<LoginRequest> loginValidator,
        IValidator<RegisterRequest> registerValidator,
        TimeProvider timeProvider)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _loginValidator = loginValidator;
        _registerValidator = registerValidator;
        _timeProvider = timeProvider;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = Email.Create(request.Email);
        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new User(
            Guid.NewGuid(),
            email,
            Currency.PLN,
            _passwordHasher.Hash(request.Password));

        var response = CreateTokenPair(user);
        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = Email.Create(request.Email);
        var user = await _userRepository.GetUserByEmailAsync(email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var response = CreateTokenPair(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<AuthResponse> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        var tokenHash = HashRefreshToken(request.RefreshToken);
        var user = await _userRepository.GetUserByRefreshTokenHashAsync(tokenHash, cancellationToken);

        if (user?.RefreshTokenExpiresAtUtc is not DateTime expiresAtUtc || expiresAtUtc <= _timeProvider.GetUtcNow().UtcDateTime)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        var response = CreateTokenPair(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task LogoutAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return;
        }

        var user = await _userRepository.GetUserByRefreshTokenHashAsync(
            HashRefreshToken(request.RefreshToken),
            cancellationToken);

        if (user is null)
        {
            return;
        }

        user.RevokeRefreshToken();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private AuthResponse CreateTokenPair(User user)
    {
        var accessToken = _jwtTokenGenerator.GenerateToken(
            new TokenUserContext(user.Id, user.Email.Value));
        var refreshToken = CreateRefreshToken();
        var refreshTokenExpiresAtUtc = _timeProvider.GetUtcNow().UtcDateTime.Add(RefreshTokenLifetime);

        user.SetRefreshToken(HashRefreshToken(refreshToken), refreshTokenExpiresAtUtc);

        return new AuthResponse(
            accessToken.Value,
            refreshToken,
            accessToken.ExpiresAtUtc,
            refreshTokenExpiresAtUtc);
    }

    private static string CreateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static string HashRefreshToken(string refreshToken)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
