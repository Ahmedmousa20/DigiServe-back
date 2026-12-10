using Core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Queries.GetUsersByRoleIds;

public sealed record GetUsersByRoleIdsQuery(string[] RoleIds) : IRequest<List<UserProfileModel>>;
