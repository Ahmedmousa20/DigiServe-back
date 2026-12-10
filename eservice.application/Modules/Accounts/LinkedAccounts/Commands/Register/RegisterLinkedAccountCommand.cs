using Core.Models.Login;
using core.Models.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Commands.Register;

public sealed record RegisterLinkedAccountCommand(RegisterLinkedAccountModel Model) : IRequest<UserProfileModel>;
