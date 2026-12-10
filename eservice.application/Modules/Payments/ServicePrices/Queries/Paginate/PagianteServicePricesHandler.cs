using AutoMapper;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Payments.ServicePrices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.Payments.ServicePrices.Queries.Paginate;

internal sealed class PagianteServicePricesHandler(IServicePriceRepository servicePriceRepository, IMapper mapper)
    : IRequestHandler<PaginateServicePricesQuery, PaginatedResult<ReadServicePriceModel>>
{
    public async Task<PaginatedResult<ReadServicePriceModel>> Handle(
        PaginateServicePricesQuery request,
        CancellationToken cancellationToken
    )
    {
        var result = await servicePriceRepository.PaginateAsync(
            request.Paging,
            includes: x => x.Include(i => i.Service),
            cancellationToken: cancellationToken
        );

        return new()
        {
            List = mapper.Map<List<ReadServicePriceModel>>(result.List),
            PaginationInfo = result.PaginationInfo,
        };
    }
}
