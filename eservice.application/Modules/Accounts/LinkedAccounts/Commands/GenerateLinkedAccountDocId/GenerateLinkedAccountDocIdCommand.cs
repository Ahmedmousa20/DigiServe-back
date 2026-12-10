using core.Models.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Commands.GenerateLinkedAccountDocId;

public sealed record GenerateLinkedAccountDocIdCommand(int linkedAccountId) : IRequest<LinkedAccountModel>;
