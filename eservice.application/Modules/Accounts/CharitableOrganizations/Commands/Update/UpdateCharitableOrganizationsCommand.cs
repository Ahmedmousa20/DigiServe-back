using core.Models.Accounts.CharitableOrganizations.ReadModels;
using core.Models.Accounts.CharitableOrganizations.WriteModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Commands.Update;

public sealed record UpdateCharitableOrganizationsCommand(
    int LinkedAccountId,
    WriteCharitableOrganizationsDataModel Model
) : IRequest<ApiResponse<ReadCharitableOrganizationsModel>>;
