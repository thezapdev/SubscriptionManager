using MediatR;
using SubscriptionManager.Application.Authentication.DTOs;

namespace SubscriptionManager.Application.Authentication.Commands;

public sealed record LoginUserCommand(string Email,string Password) : IRequest<GeneratedAccessToken>;