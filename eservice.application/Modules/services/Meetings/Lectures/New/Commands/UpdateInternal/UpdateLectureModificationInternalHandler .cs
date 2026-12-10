using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Lectures.New.Commands.UpdateInternal;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Internal;

internal sealed class UpdateLectureModificationInternalHandler(
    ILectureModificationRepository LectureModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateLectureModificationInternalCommend>
{
    public async Task Handle(UpdateLectureModificationInternalCommend request, CancellationToken cancellationToken)
    {
        if (request.Model is null)
            return;

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var LectureModification = await LectureModificationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == LectureModification.RequestNumber,
            cancellationToken
        );

        if (request.Model.dateModel != null)
        {
            LectureModification.DueAppointment = request.Model.dateModel.DueAppointment;
            LectureModification.IssueAppointment = request.Model.dateModel.IssueAppointment;

            LectureModification.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;

            LectureModification.IssueDateHijri = request.Model.dateModel.issueDateHijri;
        }
        if (request.Model.nameModel != null)
        {
            LectureModification.NameEn = request.Model.nameModel.NameEn;
            LectureModification.NameAr = request.Model.nameModel.NameAr;
            LectureModification.ShortName = request.Model.nameModel.ShortName;

            inbox.NameEn = request.Model.nameModel.NameEn;
            inbox.NameAr = request.Model.nameModel.NameAr;
            inbox.ShortName = request.Model.nameModel.ShortName;
        }

        LectureModificationRepository.Update(LectureModification);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
