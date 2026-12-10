using core.Models.Orders;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Companies.Commands.Update;

public sealed record UpdateCompanyCommand(int LinkedAccountId, CompanyModel Model)
    : IRequest<ApiResponse<CompanyModel>>;
