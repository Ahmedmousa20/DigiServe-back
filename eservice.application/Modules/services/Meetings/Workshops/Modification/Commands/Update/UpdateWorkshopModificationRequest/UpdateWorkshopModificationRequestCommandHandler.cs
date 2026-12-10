using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.Update;

internal class UpdateWorkshopModificationRequestHandler(
    IWorkshopModificationRepository workshopModificationRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateWorkshopModificationRequestCommand, bool>
{
    public async Task<bool> Handle(
        UpdateWorkshopModificationRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var entity = await workshopModificationRepository.GetByIdAsync(request.Id, cancellationToken);
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == entity.RequestNumber,
            cancellationToken
        );

        mapper.Map(request.request, entity);
        mapper.Map(request.request, inbox);

        workshopModificationRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
