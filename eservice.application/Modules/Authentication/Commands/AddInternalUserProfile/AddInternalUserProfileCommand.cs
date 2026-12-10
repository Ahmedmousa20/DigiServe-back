using core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Commands;

public sealed record AddInternalUserProfileCommand(InternalUserProfileModel Model) : IRequest<InternalUserProfileModel>;
