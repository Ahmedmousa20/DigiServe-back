using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.Conferences.New;
using core.Extensions;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Summit.Modification;
using core.Models.Services.RequestActionLogs;
using core.Models.Services.Summit.Conferences.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.Conferences.Modification;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.Conferences.Modification.Queries.GetDetailsByRequestNumber;

public class GetConferenceModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    IConferenceModificationRepository conferenceModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Conference> ConferenceRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetConferenceModificationDetailsByRequestNumberQuery, ConferenceModificationConcatedModel>
{
    public async Task<ConferenceModificationConcatedModel> Handle(
        GetConferenceModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var conferenceModification = await conferenceModificationRepository.GetByRequestNumber(request.requestNumber);

        var conferenceModificationInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        if (conferenceModification is null || conferenceModificationInbox is null)
            throw new KeyNotFoundException($"Request {request.requestNumber} not found.");

        var conference = (
            await ConferenceRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == conferenceModificationInbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();

        if (conference is null)
            throw new KeyNotFoundException($"Parent request {conferenceModificationInbox.ParentRequestNumber} not found.");

        var conferenceInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == conference.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var conferenceModificationModel = mapper.Map<ConferenceModificationConcatedModel>(conferenceModification);

        if (
            conferenceModificationInbox != null
            && !string.IsNullOrEmpty(conferenceModificationInbox.EmployeeNameEn)
            && !string.IsNullOrEmpty(conferenceModificationInbox.EmployeeNameAr)
        )
        {
            conferenceModificationModel.AssigneeName = conferenceModificationInbox.EmployeeNameEn;
            conferenceModificationModel.AssigneeNameAr = conferenceModificationInbox.EmployeeNameAr;
        }

        conferenceModificationModel.DurationDays =
            conferenceModification.IssueDateGregorian.HasValue() && conferenceModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        conferenceModification.DueDateGregorian.Date - conferenceModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == conferenceModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        conferenceModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        conferenceModificationModel.StatusNameAr = conferenceModificationInbox.StatusNameAr;
        conferenceModificationModel.StatusNameEn = conferenceModificationInbox.StatusNameEn;

        var inboxStatus = (ApplicationRequestStatus)conferenceModificationInbox.FKStatusId;

        var shouldForceUnderProcessing =
            inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
            || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
            || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
            || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
            || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
            || inboxStatus == ApplicationRequestStatus.ReturnedForModification;

        if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            conferenceModificationModel.StatusNameAr = "قيد الدراسة";
            conferenceModificationModel.StatusNameEn = "Under Processing";
        }

        conferenceModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(conferenceModification);
        conferenceModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(
            conferenceModification
        );
        conferenceModificationModel.ServiceNameAr = conferenceModification.Service.NameAr;
        conferenceModificationModel.ServiceNameEn = conferenceModification.Service.Name;

        conferenceModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(conferenceModification);
        conferenceModificationModel.SummitDate = mapper.Map<SummitDateModel>(conferenceModification);

        conferenceModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            conferenceModification
        );

        conferenceModificationModel.LocalAttendeesNumber = conference.LocalAttendeesNumber;
        conferenceModificationModel.InternationalAttendeesNumber = conference.InternationalAttendeesNumber;

        conferenceModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(conferenceModificationInbox);
        conferenceModificationModel.Conference = conference;

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            conferenceModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        conferenceModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        conferenceModificationModel.ParentApplicationNumber = conferenceInbox?.ApplicationNumber;
        conferenceModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(conference);
        conferenceModificationModel.SummitDetails.StatusNameAr = conferenceInbox?.StatusNameAr;
        conferenceModificationModel.SummitDetails.StatusNameEn = conferenceInbox?.StatusNameEn;
        conferenceModificationModel.SummitDetails.CityNameAr = conferenceInbox?.CityAr;
        conferenceModificationModel.SummitDetails.CityNameEn = conferenceInbox?.CityEn;
        conferenceModificationModel.SummitDetails.ServiceNameAr = conferenceInbox?.ServiceNameAr;
        conferenceModificationModel.SummitDetails.ServiceNameEn = conferenceInbox?.ServiceNameEn;
        conferenceModificationModel.SummitDetails.EntityAr = conferenceInbox?.EntityAr;
        conferenceModificationModel.SummitDetails.EntityEn = conferenceInbox?.EntityEn;
        conferenceModificationModel.SummitDetails.LicenceNumber = conferenceInbox?.LicenceNumber ?? 0;
        conferenceModificationModel.SummitDetails.LocationNameAr = conference.Location?.NameAr;
        conferenceModificationModel.SummitDetails.LocationNameEn = conference.Location?.NameEn;
        conferenceModificationModel.SummitDetails.LocationId = conference.Location?.Id;
        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            conferenceModificationInbox.EntityTypeId,
            (int)conferenceModificationInbox.FkLinkedAccountId,
            cancellationToken
        );

        conferenceModificationModel.EntityNameAr = entityName.NameAr;
        conferenceModificationModel.EntityNameEn = entityName.NameEn;
        return conferenceModificationModel;
    }
}
