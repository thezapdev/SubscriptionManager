using Microsoft.AspNetCore.Identity;
using SubscriptionManager.Application.Interfaces;

namespace SubscriptionManager.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _hasher = new();
    
    public string Hash(string password)
    {
       return _hasher.HashPassword(null!,password);
    }

    public bool Verify(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(null!,hashedPassword, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}