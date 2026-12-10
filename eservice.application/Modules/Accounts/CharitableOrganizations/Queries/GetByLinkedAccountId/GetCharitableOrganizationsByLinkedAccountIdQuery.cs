using core.Models.Accounts.CharitableOrganizations.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.GetByLinkedAccountId;

public sealed record GetCharitableOrganizationsByLinkedAccountIdQuery(int LinkedAccountId)
    : IRequest<ApiResponse<ReadCharitableOrganizationsModel>>;
