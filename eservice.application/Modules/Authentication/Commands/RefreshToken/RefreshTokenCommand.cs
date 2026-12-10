using Core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(int LinkedAccount = 0) : IRequest<RefreshTokenResult>;
