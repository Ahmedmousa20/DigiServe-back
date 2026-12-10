using Core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.Queries.GetAllBYRoleId;

public sealed record GetAllByRoleIdQuery(string RoleId)
    : IRequest<IEnumerable<RoleActionDefaultModel>>;
