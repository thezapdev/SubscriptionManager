using MediatR;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.ValueObjects;

namespace SubscriptionManager.Application.Authentication.Commands;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand,string>
{
    
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LoginUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<string> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        
        var user = await _userRepository.GetUserByEmailAsync(email,cancellationToken);
        
        if(user is null)
        {
            throw new UnauthorizedAccessException("Invalid email");
        }
        
        // Weryfikacja hasła
        // Generowanie JWT

        return "jwt-token";
    }
}