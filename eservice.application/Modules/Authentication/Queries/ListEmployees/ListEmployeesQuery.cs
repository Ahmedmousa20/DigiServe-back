using core.FilterParamsModels.Auth;
using core.Models.Auth;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Authentication.Queries.ListEmployees;

public sealed record ListEmployeesQuery(ListEmpoyeesFilter Filter)
    : IRequest<PaginatedResult<ListEmployeesResultModel>>;
