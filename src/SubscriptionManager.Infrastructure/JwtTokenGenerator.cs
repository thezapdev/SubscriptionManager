using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Interfaces;

namespace SubscriptionManager.Infrastructure;

public sealed class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtOptions _options;

    public JwtTokenGenerator(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public GeneratedAccessToken GenerateToken(TokenUserContext user)
    {
        var signingKey = _options.SigningKey;
        if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            throw new InvalidOperationException(
                "Configure Authentication:Jwt:SigningKey with at least 32 bytes before issuing JWTs.");
        }

        var now = DateTime.UtcNow;
        var accessTokenMinutes = _options.AccessTokenMinutes;
        if (accessTokenMinutes is < 1 or > 60)
        {
            throw new InvalidOperationException(
                "Authentication:Jwt:AccessTokenMinutes must be between 1 and 60.");
        }

        var expiresAtUtc = now.AddMinutes(accessTokenMinutes);
        var issuer = _options.Issuer;
        var audience = _options.Audience;
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
        };
        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            now,
            expiresAtUtc,
            credentials);

        return new GeneratedAccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
