using Core.Models.Auth;
using Core.Models.Auth.Register;
using MediatR;

namespace services.Modules.Authentication.Commands.Login;

public sealed record RegisterCommand(RegisterModel Model) : IRequest<AuthModel>;
