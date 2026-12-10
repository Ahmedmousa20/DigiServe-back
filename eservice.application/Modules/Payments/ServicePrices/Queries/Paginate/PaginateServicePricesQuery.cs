using core.Models.Payments;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Queries.Paginate;

public sealed record PaginateServicePricesQuery : IRequest<PaginatedResult<ReadServicePriceModel>>
{
    public PagingAndSortingParams Paging { get; set; }
}
