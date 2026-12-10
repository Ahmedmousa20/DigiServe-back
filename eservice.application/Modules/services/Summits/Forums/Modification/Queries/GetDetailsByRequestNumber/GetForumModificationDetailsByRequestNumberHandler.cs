using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.Forums.New;
using core.Extensions;
using core.Models.Payments;
using core.Models.services;
using core.Models.Services.RequestActionLogs;
using core.Models.Services.Summit.Forums.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.Forums.Modification;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.Forums.Modification.Queries.GetDetailsByRequestNumber;

internal class GetForumModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    IForumModificationRepository forumModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Forum> forumRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetForumModificationDetailsByRequestNumberQuery, ForumModificationConcatedModel>
{
    public async Task<ForumModificationConcatedModel> Handle(
        GetForumModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var forumModification = await forumModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var forum = (
            await forumRepository.GetWithIncludesAndConditionAsync(
                f => f.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();
        var forumMainRequestInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == forum.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();
        var forumModificationModel = mapper.Map<ForumModificationConcatedModel>(forumModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            forumModificationModel.AssigneeName = inbox.EmployeeNameEn;
            forumModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        forumModificationModel.DurationDays =
            forumModification.IssueDateGregorian.HasValue() && forumModification.DueDateGregorian.HasValue()
                ? (int?)(forumModification.DueDateGregorian.Date - forumModification.IssueDateGregorian.Date).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i => i.FKRequestId == forumModificationModel.RequestNumber)
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        forumModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        forumModificationModel.StatusNameAr = inbox.StatusNameAr;
        forumModificationModel.StatusNameEn = inbox.StatusNameEn;

        var inboxStatus = (ApplicationRequestStatus)inbox.FKStatusId;

        var shouldForceUnderProcessing =
            inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
            || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
            || inboxStatus == ApplicationRequestStatus.UnderProcessing
            || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
            || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
            || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
            || inboxStatus == ApplicationRequestStatus.ReturnedForModification;
        if (
            RoleNames
                .RoleRank.Select(x => x.Key)
                .Intersect(RoleNames.GetRolNamesByIds(userContext.RoleIds.Value.ToList()))
                .Any()
        ) //not applicant
        {
            forumModificationModel.StatusNameAr = inbox.StatusNameAr;
            forumModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            forumModificationModel.StatusNameAr = "قيد الدراسة";
            forumModificationModel.StatusNameEn = "Under Processing";
        }

        forumModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(forumModification);
        forumModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(forumModification);
        forumModificationModel.ServiceNameAr = forumModification.Service.NameAr;
        forumModificationModel.ServiceNameEn = forumModification.Service.Name;

        forumModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(forumModification);
        forumModificationModel.SummitDate = mapper.Map<SummitDateModel>(forumModification);

        forumModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(forumModification);

        forumModificationModel.LocalAttendeesNumber = forum.LocalAttendeesNumber;
        forumModificationModel.InternationalAttendeesNumber = forum.InternationalAttendeesNumber;

        forumModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        forumModificationModel.Forum = forum;

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            forumModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        forumModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        forumModificationModel.ParentApplicationNumber = forumMainRequestInbox?.ApplicationNumber;
        forumModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(forum);
        forumModificationModel.SummitDetails.StatusNameAr = forumMainRequestInbox?.StatusNameAr;
        forumModificationModel.SummitDetails.StatusNameEn = forumMainRequestInbox?.StatusNameEn;
        forumModificationModel.SummitDetails.CityNameAr = forumMainRequestInbox?.CityAr;
        forumModificationModel.SummitDetails.CityNameEn = forumMainRequestInbox?.CityEn;
        forumModificationModel.SummitDetails.ServiceNameAr = forumMainRequestInbox?.ServiceNameAr;
        forumModificationModel.SummitDetails.ServiceNameEn = forumMainRequestInbox?.StatusNameEn;
        forumModificationModel.SummitDetails.EntityAr = forumMainRequestInbox?.EntityAr;
        forumModificationModel.SummitDetails.EntityEn = forumMainRequestInbox?.EntityEn;
        forumModificationModel.SummitDetails.LicenceNumber = forumMainRequestInbox?.LicenceNumber ?? 0;
        forumModificationModel.SummitDetails.LocationNameAr = forum.Location?.NameAr;
        forumModificationModel.SummitDetails.LocationNameEn = forum.Location?.NameEn;
        forumModificationModel.SummitDetails.LocationId = forum.Location?.Id;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        forumModificationModel.SummitDetails.EntityNameAr = entityName.NameAr;
        forumModificationModel.SummitDetails.EntityNameEn = entityName.NameEn;
        return forumModificationModel;
    }
}
