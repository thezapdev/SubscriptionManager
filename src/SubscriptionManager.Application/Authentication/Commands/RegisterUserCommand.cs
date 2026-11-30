using MediatR;

namespace SubscriptionManager.Application.Authentication.Commands;

public record RegisterUserCommand(string Email,string Password,string? PrefferedCurrency = null) : IRequest<Guid>
{
    
}