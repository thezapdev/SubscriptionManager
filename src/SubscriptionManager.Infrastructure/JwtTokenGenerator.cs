using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Interfaces;

namespace SubscriptionManager.Infrastructure;

public sealed class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public GeneratedAccessToken GenerateToken(TokenUserContext user)
    {
        var signingKey = _configuration["Authentication:Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            throw new InvalidOperationException(
                "Configure Authentication:Jwt:SigningKey with at least 32 bytes before issuing JWTs.");
        }

        var now = DateTime.UtcNow;
        var accessTokenMinutes = _configuration.GetValue<int?>("Authentication:Jwt:AccessTokenMinutes") ?? 15;
        if (accessTokenMinutes is < 1 or > 60)
        {
            throw new InvalidOperationException(
                "Authentication:Jwt:AccessTokenMinutes must be between 1 and 60.");
        }

        var expiresAtUtc = now.AddMinutes(accessTokenMinutes);
        var issuer = _configuration["Authentication:Jwt:Issuer"] ?? "SubscriptionManager";
        var audience = _configuration["Authentication:Jwt:Audience"] ?? "SubscriptionManager.Client";
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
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
