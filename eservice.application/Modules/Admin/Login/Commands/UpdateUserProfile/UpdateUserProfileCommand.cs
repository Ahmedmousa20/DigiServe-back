using Core.Models.Login;
using MediatR;

namespace services.Modules.Admin.Login.Commands.Update;

public sealed record UpdateUserProfileCommand(UserProfileModel Model) : IRequest<UserProfileModel>;
