using MediatR;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.Entities;
using SubscriptionManager.Domain.ValueObjects;

namespace SubscriptionManager.Application.Authentication.Commands;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand,Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
      var email = Email.Create(request.Email);
      var passwordHash = _passwordHasher.Hash(request.Password);
      var currency = request.PrefferedCurrency is not null
          ? Currency.FromCode(request.PrefferedCurrency)
          : Currency.PLN;
      var user = new User(Guid.NewGuid(), email, currency, passwordHash);
      
      await _userRepository.AddAsync(user,cancellationToken);

      return user.Id;
    }
}
