using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.Application.Interfaces;

public interface IJwtTokenGenerator
{
    GeneratedAccessToken GenerateToken(TokenUserContext user);
}
