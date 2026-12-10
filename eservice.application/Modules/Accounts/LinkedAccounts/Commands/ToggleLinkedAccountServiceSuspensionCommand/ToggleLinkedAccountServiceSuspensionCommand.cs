using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Commands.ToggleLinkedAccountServiceSuspensionCommand;

public record ToggleLinkedAccountServiceSuspensionCommand(int Id) : IRequest<bool>;
