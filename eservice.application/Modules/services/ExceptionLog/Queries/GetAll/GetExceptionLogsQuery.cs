using core.Dtos;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.services.ExceptionLog.Queries.GetAll
{
    public sealed record GetExceptionLogsQuery(PagingAndSortingParams PaginationParams)
        : IRequest<PaginatedResult<ExceptionLogDto>>;
}
