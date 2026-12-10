using AutoMapper;
using core.Models.Payments;
using infra.Repository.Modules.Payments.ServicePrices;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Queries.GetByServiceId;

internal sealed class GetServicePriceByServiceIdHandler(IServicePriceRepository servicePriceRepository, IMapper mapper)
    : IRequestHandler<GetServicePriceByServiceIdQuery, ReadServicePriceModel>
{
    public async Task<ReadServicePriceModel> Handle(
        GetServicePriceByServiceIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var servicePrice = (
            await servicePriceRepository.FindByConditionAsync(x =>
                x.FkServiceId == request.serviceId && x.Local == request.isLocal
            )
        ).FirstOrDefault();
        return mapper.Map<ReadServicePriceModel>(servicePrice);
    }
}
