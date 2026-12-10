using Core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Commands.LoginInternal;

public sealed record LoginInternalCommand(LoginInternalModel Model) : IRequest<AuthModel>;
