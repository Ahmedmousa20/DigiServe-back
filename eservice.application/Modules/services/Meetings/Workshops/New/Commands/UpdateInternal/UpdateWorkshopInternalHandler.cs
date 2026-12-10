using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Workshops.New.Commands.UpdateInternal;

namespace services.Modules.services.Meetings.Workshops.New.Commands.Internal;

internal sealed class UpdateWorkshopInternalHandler(
    IWorkshopRepository workshopRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateWorkshopInternalCommend>
{
    public async Task Handle(UpdateWorkshopInternalCommend request, CancellationToken cancellationToken)
    {
        if (request.Model is null)
            return;

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var workshop = await workshopRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == workshop.RequestNumber,
            cancellationToken
        );

        if (request.Model.dateModel != null)
        {
            workshop.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
            workshop.DueDateGregorian = request.Model.dateModel.DueDateGregorian;
            workshop.IssueAppointment = request.Model.dateModel.IssueAppointment;
            workshop.DueAppointment = request.Model.dateModel.DueAppointment;
            workshop.DueDateHijri = request.Model.dateModel.DueDateHijri;
            workshop.IssueDateHijri = request.Model.dateModel.IssueDateHijri;

            inbox.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
            inbox.DueDateGregorian = request.Model.dateModel.DueDateGregorian;
            inbox.DueAppointment = request.Model.dateModel.DueAppointment;
            inbox.IssueAppointment = request.Model.dateModel.IssueAppointment;
            inbox.IssueDateGregorian = request.Model.dateModel.IssueDateGregorian;
        }
        if (request.Model.nameModel != null)
        {
            workshop.NameEn = request.Model.nameModel.NameEn;
            workshop.NameAr = request.Model.nameModel.NameAr;
            workshop.ShortName = request.Model.nameModel.ShortName;

            inbox.NameEn = request.Model.nameModel.NameEn;
            inbox.NameAr = request.Model.nameModel.NameAr;
            inbox.ShortName = request.Model.nameModel.ShortName;
        }

        workshopRepository.Update(workshop);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
