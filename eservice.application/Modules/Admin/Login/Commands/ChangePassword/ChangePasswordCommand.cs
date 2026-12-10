using core.Models.Login;
using MediatR;

namespace services.Modules.Admin.Login.Commands.ChangePassword;

public sealed record ChangePasswordCommand(ChangePasswordModel Model) : IRequest;
