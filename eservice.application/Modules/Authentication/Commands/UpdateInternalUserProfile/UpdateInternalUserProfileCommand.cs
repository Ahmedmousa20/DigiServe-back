using core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Commands.UpdateInternalUserProfile;

public sealed record UpdateInternalUserProfileCommand(UpdateInternalUserProfileModel Model)
    : IRequest<InternalUserProfileModel> { }
