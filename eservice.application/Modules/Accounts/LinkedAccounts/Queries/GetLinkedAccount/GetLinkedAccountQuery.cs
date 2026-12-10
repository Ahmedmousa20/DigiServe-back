using core.Models.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccount;

public record GetLinkedAccountQuery(int LinkedAccountId) : IRequest<LinkedAccountModel>;
