using core.Models.Orders;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Companies.Queries.GetByRequestNumber;

public sealed record GetCompanyByRequestNumberQuery(string RequestNumber) : IRequest<ApiResponse<CompanyModel>>;
