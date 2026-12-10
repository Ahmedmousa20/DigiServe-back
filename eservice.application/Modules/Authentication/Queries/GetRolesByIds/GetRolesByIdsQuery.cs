using core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Queries.GetRolesByIds;

public sealed record GetRolesByIdsQuery(List<string> ids) : IRequest<List<AuthRole>> { }
