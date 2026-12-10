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
using core.Models.Services.Meetings.Internships.New.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetByRequestNumber;

internal sealed class GetInternshipByRequestNumberHandler(
    IInternshipRepository internshipRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService,
    IEventReportRepository eventReportRepository
) : IRequestHandler<GetInternshipByRequestNumberQuery, InternshipReadModel>
{
    public async Task<InternshipReadModel> Handle(
        GetInternshipByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var internship = await internshipRepository.GetByIdForReviewByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == internship.RequestNumber,
            cancellationToken
        );

        var internshipModel = mapper.Map<InternshipReadModel>(internship);
        internshipModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(internship);

        if (internship.Halls.Any())
        {
            internshipModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                internship.Halls.Select(x => x.Hall)
            );
        }

        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == internship.RequestNumber,
            q => q.Include(a => a.Status).Include(x => x.CurrentAssigneeUser).ThenInclude(x => x.Profile),
            cancellationToken
        );

        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == internship.RequestNumber)
            .ToListAsync(cancellationToken);

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == internship.RequestNumber)
            .ToListAsync(cancellationToken);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            internship.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        internshipModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        internshipModel.ServiceAttachments = new ServiceAttachmentModel
        {
            Urls = serviceAttachments.Select(x => x.AttachmentUrl).ToList(),
        };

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
                applicationInbox.StatusNameEn = "License Issued";
            }
        }

        if (applicationInbox != null && !isInternalUser && shouldForceUnderProcessing)
        {
            applicationInbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            applicationInbox.StatusNameAr = "قيد الدراسة";
            applicationInbox.StatusNameEn = "Under Processing";
        }

        internshipModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        internshipModel.ApplicationNumber = applicationInbox.ApplicationNumber;
        internshipModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);

        var report = await eventReportRepository.GetRequestReport(internship.RequestNumber, cancellationToken);
        if (report is not null)
        {
            internshipModel.RelatedRequestsModel.Add(report);
        }

        internshipModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(internship);

        internshipModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(internship);

        internshipModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(internship);

        internshipModel.InternshipCategoryAndAddressModel = mapper.Map<InternshipCategoryAndAddressReadModel>(
            internship
        );

        if (internship.InternshipMediaCoverageLevels.Any())
        {
            var coverages = internship.InternshipMediaCoverageLevels.Select(x => x.MediaCoverageLevel);

            internshipModel.InternshipCategoryAndAddressModel.LevelOfMediaCoveragesSepratedByComma = new LookupModel
            {
                LookupAr = string.Join("+ ", coverages.Select(x => x.LookupAr).Where(s => s.HasValue())),
                LookupEn = string.Join("+ ", coverages.Select(x => x.LookupEn).Where(s => s.HasValue())),
            };
        }

        internshipModel.Invoice = mapper.Map<InvoiceModel>(invoice);

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            applicationInbox.EntityTypeId,
            (int)applicationInbox.FkLinkedAccountId,
            cancellationToken
        );

        internshipModel.EntityNameAr = entityName.NameAr;
        internshipModel.EntityNameEn = entityName.NameEn;

        return internshipModel;
    }
}
