using Core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Commands.AddUserProfile;

public sealed record AddUserProfileCommand(UserProfileModel Model) : IRequest<UserProfileModel>;
