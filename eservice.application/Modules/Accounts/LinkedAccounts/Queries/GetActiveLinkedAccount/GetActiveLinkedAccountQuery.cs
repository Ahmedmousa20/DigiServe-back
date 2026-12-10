using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;

public sealed record GetActiveLinkedAccountQuery(int LinkedAccountId) : IRequest;
