using Core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Query;

public record GetUserByRoleIdQuery(string RoleId) : IRequest<IEnumerable<ApplicationUser>> { }
