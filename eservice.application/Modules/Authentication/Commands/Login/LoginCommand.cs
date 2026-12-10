using Core.Models.Auth;
using Core.Models.Auth.Login;
using MediatR;

namespace services.Modules.Authentication.Commands.Login;

public sealed record LoginCommand(LoginModel Model) : IRequest<AuthModel>;
