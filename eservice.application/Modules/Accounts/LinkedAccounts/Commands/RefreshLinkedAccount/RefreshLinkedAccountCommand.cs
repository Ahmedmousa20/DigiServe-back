using Core.Models.Auth;
using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Commands.RefreshLinkedAccount;

public sealed record RefreshLinkedAccountCommand(int LinkedAccountId) : IRequest<AuthModel>;
