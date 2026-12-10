using core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Commands.ConfirmChangePassword;

public sealed record ChangeOtherPasswordCommand(ResetOtherPassword Model) : IRequest<bool>;
