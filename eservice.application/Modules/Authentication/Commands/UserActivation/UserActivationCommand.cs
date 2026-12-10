using core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Commands.UserActivation;

public sealed record UserActivationCommand(UserActivationModel Model) : IRequest<bool>;
