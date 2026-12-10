using core.Models.Accounts.CharitableOrganizations.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.GetByRequestNumber;

public sealed record GetCharitableOrganizationsByRequestNumberQuery(string RequestNumber)
    : IRequest<ApiResponse<ReadCharitableOrganizationsModel>>;
