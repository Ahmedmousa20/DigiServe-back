using AutoMapper;
using core.Entities.Payments;
using core.Entities.Services;
using core.Extensions;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetByRequestNumber;

internal sealed class GetGatheringByRequestNumberHandler(
    IGatheringRepository gatheringRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService,
    IEventReportRepository eventReportRepository
) : IRequestHandler<GetGatheringByRequestNumberQuery, GatheringReadModel>
{
    public async Task<GatheringReadModel> Handle(
        GetGatheringByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var gathering = await gatheringRepository.GetByIdForReviewByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == gathering.RequestNumber,
            cancellationToken
        );

        var gatheringModel = mapper.Map<GatheringReadModel>(gathering);
        gatheringModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(gathering);

        if (gathering.Halls.Any())
        {
            gatheringModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                gathering.Halls.Select(x => x.Hall)
            );
        }

        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == gathering.RequestNumber,
            cancellationToken
        );

        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == gathering.RequestNumber)
            .ToListAsync(cancellationToken);

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == gathering.RequestNumber)
            .ToListAsync(cancellationToken);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            gathering.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        gatheringModel.ApplicationNumber = applicationInbox.ApplicationNumber;
        gatheringModel.ServiceAttachment = mapper.Map<List<ServiceAttachmentModel>>(serviceAttachments);
        gatheringModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        // معالجة الـ Status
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
                applicationInbox.StatusNameEn = "License Issued ";
            }
        }

        if (applicationInbox != null && !isInternalUser && shouldForceUnderProcessing)
        {
            applicationInbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            applicationInbox.StatusNameAr = "قيد الدراسة";
            applicationInbox.StatusNameEn = "Under Processing";
        }

        gatheringModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        gatheringModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);

        var report = await eventReportRepository.GetRequestReport(gathering.RequestNumber, cancellationToken);
        if (report is not null)
        {
            gatheringModel.RelatedRequestsModel.Add(report);
        }
        gatheringModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(gathering);
        gatheringModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(gathering);
        gatheringModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(gathering);
        gatheringModel.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressReadModel>(
            gathering
        );

        if (gathering.GatheringMediaCoverageLevels.Any())
        {
            var coverages = gathering.GatheringMediaCoverageLevels.Select(x => x.MediaCoverageLevel);

            gatheringModel.MeetingRequestCategoryAndAddressModel.LevelOfMediaCoveragesSepratedByComma =
                new LookupModel()
                {
                    LookupAr = string.Join("+ ", coverages.Select(x => x.LookupAr).Where(s => s.HasValue())),
                    LookupEn = string.Join("+ ", coverages.Select(x => x.LookupEn).Where(s => s.HasValue())),
                };
        }
        gatheringModel.Invoice = mapper.Map<InvoiceModel>(invoice);

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            applicationInbox.EntityTypeId,
            (int)applicationInbox.FkLinkedAccountId,
            cancellationToken
        );

        gatheringModel.EntityNameAr = entityName.NameAr;
        gatheringModel.EntityNameEn = entityName.NameEn;
        return gatheringModel;
    }
}
