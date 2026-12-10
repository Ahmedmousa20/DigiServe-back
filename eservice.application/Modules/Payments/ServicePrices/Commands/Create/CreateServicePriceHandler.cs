using AutoMapper;
using core.Entities.Payments;
using core.Models.Payments;
using infra.Repository.Modules.Payments.ServicePrices;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Commands.Create;

internal sealed class CreateServicePriceHandler(
    IUnitOfWork unitOfWork,
    IServicePriceRepository servicePriceRepository,
    IMapper mapper
) : IRequestHandler<CreateServicePriceCommand, ReadServicePriceModel>
{
    public async Task<ReadServicePriceModel> Handle(
        CreateServicePriceCommand request,
        CancellationToken cancellationToken
    )
    {
        var servicePrice = mapper.Map<ServicePrice>(request.Model);
        await servicePriceRepository.AddAsync(servicePrice, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ReadServicePriceModel>(servicePrice);
    }
}
