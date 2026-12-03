using System.ComponentModel.DataAnnotations;

namespace SubscriptionManager.Application.Authentication.DTOs;

public sealed class JwtOptions
{
    public const string SectionName = "Authentication:Jwt";
    
    [Required, MinLength(32)] public string SigningKey { get; init; } = string.Empty;
    [Required] public string Issuer { get; init; } = string.Empty;
    [Required] public string Audience { get; init; } = string.Empty;
    [Range(1, 60)] public int AccessTokenMinutes { get; init; } = 15;
}
