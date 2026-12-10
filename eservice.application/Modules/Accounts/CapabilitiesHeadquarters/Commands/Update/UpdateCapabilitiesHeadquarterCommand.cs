using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Update;

public sealed record UpdateCapabilitiesHeadquarterCommand(
    int LinkedAccountId,
    WriteCapabilitiesHeadquarterDataModel Model
) : IRequest<ApiResponse<ReadCapabilitiesHeadquarterModel>>;
