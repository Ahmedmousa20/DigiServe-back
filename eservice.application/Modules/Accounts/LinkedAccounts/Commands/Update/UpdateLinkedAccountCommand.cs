using core.Models.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Commands.Update;

public sealed record UpdateLinkedAccountCommand(UpdateLinkedAccountModel Model) : IRequest<LinkedAccountModel>;
