using core.Models.Accounts.ExternalAccountData;
using MediatR;

namespace services.Modules.Accounts.ExternalAccountData.Commands.UpdateExternalAccountData;

public sealed record UpdateExternalAccountDataCommand(UpdateExternalAccountDataModel Model)
    : IRequest<ExternalAccountDataModel>;
