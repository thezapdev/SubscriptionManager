using MediatR;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Domain.ValueObjects;

namespace SubscriptionManager.Application.Authentication.Commands;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand,GeneratedAccessToken>
{
    
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUserCommandHandler(IUserRepository userRepository,IPasswordHasher passwordHasher,IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordHasher = passwordHasher;
    }
    public async Task<GeneratedAccessToken> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        
        var user = await _userRepository.GetUserByEmailAsync(email,cancellationToken);
        
        if(user is null)
        {
            throw new UnauthorizedAccessException("Invalid email");
        }
        
        var isPasswordValid = _passwordHasher.Verify(user.PasswordHash, request.Password);

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var token = _jwtTokenGenerator.GenerateToken(
            new TokenUserContext(user.Id, user.Email.Value));

        return token;
    }
}