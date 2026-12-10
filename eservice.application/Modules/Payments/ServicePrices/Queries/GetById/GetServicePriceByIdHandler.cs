using AutoMapper;
using core.Models.Payments;
using infra.Repository.Modules.Payments.ServicePrices;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Queries.GetById;

internal sealed class GetServicePriceByIdHandler(IServicePriceRepository servicePriceRepository, IMapper mapper)
    : IRequestHandler<GetServicePriceByIdQuery, ReadServicePriceModel>
{
    public async Task<ReadServicePriceModel> Handle(
        GetServicePriceByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var servicePrice = await servicePriceRepository.FindByConditionAsync(
            x => x.Id == request.Id,
            cancellationToken
        );
        return mapper.Map<ReadServicePriceModel>(servicePrice);
    }
}
