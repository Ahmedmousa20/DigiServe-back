using AutoMapper;
using core.Entities.Payments;
using core.Entities.Services;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.services.Meetings.Workshops.New.ReadModels;
using core.Models.Services;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetByRequestNumber;

internal sealed class GetWorkshopByRequestNumberHandler(
    IWorkshopRepository workshopRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService,
    IEventReportRepository eventReportRepository
) : IRequestHandler<GetWorkshopByRequestNumberQuery, WorkshopReadModel>
{
    public async Task<WorkshopReadModel> Handle(
        GetWorkshopByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var workshop = await workshopRepository.GetByIdForReviewByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == workshop.RequestNumber,
            cancellationToken
        );

        var workshopModel = mapper.Map<WorkshopReadModel>(workshop);
        workshopModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(workshop);

        if (workshop.Halls.Any())
        {
            workshopModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                workshop.Halls.Select(x => x.Hall)
            );
        }

        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == workshop.RequestNumber,
            cancellationToken
        );

        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == workshop.RequestNumber)
            .ToListAsync(cancellationToken);

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == workshop.RequestNumber)
            .ToListAsync(cancellationToken);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            workshop.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        workshopModel.ApplicationNumber = applicationInbox.ApplicationNumber;

        var roleNames = userContext.RoleIds.Exist ? userContext.RoleIds.Value.ToList() : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        var shouldForceUnderProcessing = false;
        if (applicationInbox != null)
        {
            var inboxStatus = (ApplicationRequestStatus)applicationInbox.FKStatusId;

            shouldForceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
                || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
                || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
                || inboxStatus == ApplicationRequestStatus.ReturnedForModification;

            if (!shouldForceUnderProcessing && inboxStatus == ApplicationRequestStatus.LicenseIssued)
            {
                applicationInbox.FKStatusId = (int)ApplicationRequestStatus.LicenseIssued;
                applicationInbox.StatusNameAr = " تم اصدار ترخيص";
                applicationInbox.StatusNameEn = "LicenseIssued ";
            }
        }

        if (applicationInbox != null && !isInternalUser && shouldForceUnderProcessing)
        {
            applicationInbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            applicationInbox.StatusNameAr = "قيد الدراسة";
            applicationInbox.StatusNameEn = "Under Processing";
        }

        workshopModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        workshopModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        workshopModel.ServiceAttachment = mapper.Map<List<ServiceAttachmentModel>>(serviceAttachments);

        workshopModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);

        var report = await eventReportRepository.GetRequestReport(workshop.RequestNumber, cancellationToken);
        if (report is not null)
        {
            workshopModel.RelatedRequestsModel.Add(report);
        }

        workshopModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(workshop);
        workshopModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(workshop);
        workshopModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(workshop);
        workshopModel.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressReadModel>(
            workshop
        );
        workshopModel.Invoice = mapper.Map<InvoiceModel>(invoice);

        if (workshop.WorkshopMediaCoverageLevels.Any())
        {
            var coverages = workshop.WorkshopMediaCoverageLevels.Select(x => x.MediaCoverageLevel);

            workshopModel.MeetingRequestCategoryAndAddressModel.LevelOfMediaCoveragesSepratedByComma = new LookupModel()
            {
                LookupAr = string.Join(
                    "+ ",
                    coverages.Select(x => x.LookupAr).Where(s => !string.IsNullOrWhiteSpace(s))
                ),
                LookupEn = string.Join(
                    "+ ",
                    coverages.Select(x => x.LookupEn).Where(s => !string.IsNullOrWhiteSpace(s))
                ),
            };
        }

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            applicationInbox.EntityTypeId,
            (int)applicationInbox.FkLinkedAccountId,
            cancellationToken
        );

        workshopModel.EntityNameAr = entityName.NameAr;
        workshopModel.EntityNameEn = entityName.NameEn;

        return workshopModel;
    }
}
