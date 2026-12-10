using Core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Commands.ConfirmChangePassword;

public sealed record ConfirmChangePasswordCommand(ResetPasswordModel Model) : IRequest<bool>;
