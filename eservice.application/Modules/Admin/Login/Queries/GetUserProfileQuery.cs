using Core.Models.Login;
using MediatR;

namespace services.Modules.Admin.Login.Queries;

public sealed record GetUserProfileQuery : IRequest<UserProfileModel>;
