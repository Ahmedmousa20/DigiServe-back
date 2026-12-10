using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Lectures.New.Commands.UpdateInternal;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Internal;

internal sealed class UpdateLectureInternalHandler(
    ILectureRepository LectureRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateLectureInternalCommend>
{
    public async Task Handle(UpdateLectureInternalCommend request, CancellationToken cancellationToken)
    {
        if (request.Model is null)
            return;

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var Lecture = await LectureRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == Lecture.RequestNumber,
            cancellationToken
        );

        if (request.Model.dateModel != null)
        {
            Lecture.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
            Lecture.IssueDateHijri = request.Model.dateModel.issueDateHijri;
            Lecture.IssueAppointment = request.Model.dateModel.IssueAppointment;
            Lecture.DueAppointment = request.Model.dateModel.DueAppointment;
            inbox.DueAppointment = request.Model.dateModel.DueAppointment;
            inbox.IssueAppointment = request.Model.dateModel.IssueAppointment;
        }
        if (request.Model.nameModel != null)
        {
            Lecture.NameEn = request.Model.nameModel.NameEn;
            Lecture.NameAr = request.Model.nameModel.NameAr;
            Lecture.ShortName = request.Model.nameModel.ShortName;

            inbox.NameEn = request.Model.nameModel.NameEn;
            inbox.NameAr = request.Model.nameModel.NameAr;
            inbox.ShortName = request.Model.nameModel.ShortName;
        }

        LectureRepository.Update(Lecture);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
