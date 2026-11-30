using MediatR;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.Entities;
using SubscriptionManager.Domain.ValueObjects;

namespace SubscriptionManager.Application.Authentication.Commands;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand,Guid>
{
    public readonly IUserRepository  _userRepostitory;
    public readonly IPasswordHasher _passwordHasher;
    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
      var email = Email.Create(request.Email);
      var passwordHash = _passwordHasher.Hash(request.Password);
      var currency = request.PrefferedCurrency is not null ? Currency.FromCode(request.PrefferedCurrency) : null;
      var user = new User(Guid.NewGuid(), email,currency,passwordHash);
      
      await _userRepostitory.AddAsync(user,cancellationToken);

      return user.Id;
    }
}