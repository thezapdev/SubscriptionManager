using MediatR;

namespace SubscriptionManager.Application.Authentication.Commands;

public sealed record LoginUserCommand(string Email,string Password) : IRequest<string>;