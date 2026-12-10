using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Update;

internal sealed class UpdateGatheringInternalHandler(
    IGatheringRepository gatheringRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateGatheringInternalCommand>
{
    public async Task Handle(UpdateGatheringInternalCommand request, CancellationToken cancellationToken)
    {
        if (request.Model is null)
            return;

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var gathering = await gatheringRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == gathering.RequestNumber,
            cancellationToken
        );

        if (request.Model.dateModel != null)
        {
            gathering.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
            gathering.DueDateGregorian = request.Model.dateModel.DueDateGregorian;
            gathering.DueAppointment = request.Model.dateModel.DueAppointment;
            gathering.IssueAppointment = request.Model.dateModel.IssueAppointment;
            gathering.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
            gathering.DueDateHijri = request.Model.dateModel.DueDateHijri;
            gathering.IssueDateHijri = request.Model.dateModel.IssueDateHijri;

            inbox.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
            inbox.DueDateGregorian = request.Model.dateModel.DueDateGregorian;
            inbox.DueAppointment = request.Model.dateModel.DueAppointment;
            inbox.IssueAppointment = request.Model.dateModel.IssueAppointment;
            inbox.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
        }
        if (request.Model.nameModel != null)
        {
            gathering.NameEn = request.Model.nameModel.NameEn;
            gathering.NameAr = request.Model.nameModel.NameAr;
            gathering.ShortName = request.Model.nameModel.ShortName;

            inbox.NameEn = request.Model.nameModel.NameEn;
            inbox.NameAr = request.Model.nameModel.NameAr;
            inbox.ShortName = request.Model.nameModel.ShortName;
        }

        gatheringRepository.Update(gathering);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
