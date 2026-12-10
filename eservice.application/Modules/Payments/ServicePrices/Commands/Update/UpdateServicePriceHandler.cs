using System.Data;
using AutoMapper;
using core.Models.Payments;
using infra.Repository.Modules.Payments.ServicePrices;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Commands.Create;

internal sealed class UpdateServicePriceHandler(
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
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var servicePrice = await servicePriceRepository.FindByConditionAsync(
            x => x.Id == request.Model.Id,
            cancellationToken
        );
        mapper.Map(request.Model, servicePrice);
        servicePriceRepository.Update(servicePrice);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.RollbackAsync(cancellationToken);
        return mapper.Map<ReadServicePriceModel>(servicePrice);
    }
}
