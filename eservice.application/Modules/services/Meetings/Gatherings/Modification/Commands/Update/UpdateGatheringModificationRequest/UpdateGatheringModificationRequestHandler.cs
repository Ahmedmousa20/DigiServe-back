using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.Update.UpdateGatheringModificationRequest;

internal sealed class UpdateGatheringModificationRequestHandler(
    IGatheringModificationRepository gatheringModificationRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateGatheringModificationRequestCommand, bool>
{
    public async Task<bool> Handle(
        UpdateGatheringModificationRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var entity = await gatheringModificationRepository.GetByIdAsync(request.Id, cancellationToken);
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == entity.RequestNumber,
            cancellationToken
        );

        mapper.Map(request.Request, entity);
        mapper.Map(request.Request, inbox);

        gatheringModificationRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
