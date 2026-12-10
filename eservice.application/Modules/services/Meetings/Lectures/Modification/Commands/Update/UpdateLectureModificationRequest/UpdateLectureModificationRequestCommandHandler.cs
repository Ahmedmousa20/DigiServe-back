using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Commands.Update.UpdateLectureModificationRequest;

internal class UpdateLectureModificationRequestHandler(
    ILectureModificationRepository LectureModificationRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateLectureModificationRequestCommand, bool>
{
    public async Task<bool> Handle(UpdateLectureModificationRequestCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var entity = await LectureModificationRepository.GetByIdAsync(request.Id, cancellationToken);
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == entity.RequestNumber,
            cancellationToken
        );

        mapper.Map(request.request, entity);
        mapper.Map(request.request, inbox);

        LectureModificationRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
