using System.Data;
using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.UpdateInternal;

internal sealed class UpdateInternshipInternalHandler(
    IInternshipRepository internshipRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateInternshipInternalCommend>
{
    public async Task Handle(UpdateInternshipInternalCommend request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var internship = await internshipRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == internship.RequestNumber,
            cancellationToken
        );

        if (request.Model.DateModel != null)
        {
            internship.IssueDateGregorian = request.Model.DateModel.IssueDateGregorian;
            internship.DueDateGregorian = request.Model.DateModel.DueDateGregorian;
            internship.DueAppointment = request.Model.DateModel.DueAppointment;
            internship.IssueAppointment = request.Model.DateModel.IssueAppointment;
            internship.IssueDateGregorian = request.Model.DateModel.IssueDateGregorian;
            internship.DueDateHijri = request.Model.DateModel.DueDateHijri;
            internship.IssueDateHijri = request.Model.DateModel.IssueDateHijri;

            inbox.IssueDateGregorian = request.Model.DateModel.IssueDateGregorian;
            inbox.DueDateGregorian = request.Model.DateModel.DueDateGregorian;
            inbox.DueAppointment = request.Model.DateModel.DueAppointment;
            inbox.IssueAppointment = request.Model.DateModel.IssueAppointment;
            inbox.IssueDateGregorian = request.Model.DateModel.IssueDateGregorian;
        }
        if (request.Model.NameModel != null)
        {
            internship.NameEn = request.Model.NameModel.NameEn;
            internship.NameAr = request.Model.NameModel.NameAr;
            internship.ShortName = request.Model.NameModel.ShortName;

            inbox.NameEn = request.Model.NameModel.NameEn;
            inbox.NameAr = request.Model.NameModel.NameAr;
            inbox.ShortName = request.Model.NameModel.ShortName;
        }

        internshipRepository.Update(internship);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
