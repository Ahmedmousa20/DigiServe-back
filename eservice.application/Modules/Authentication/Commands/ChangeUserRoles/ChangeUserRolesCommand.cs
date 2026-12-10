using core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Commands.ChangeUserRoles;

public sealed record ChangeUserRolesCommand(ChangeUserRolesModel Model) : IRequest<bool>;
