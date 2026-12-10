using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.Seminars.New;
using core.Extensions;
using core.Models.Payments;
using core.Models.services;
using core.Models.Services.RequestActionLogs;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Seminars.Modification;
using core.Models.Services.Summit.Steps;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.Seminars.Modification;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Summits.Seminars.Modification.Queries.GetDetailsByRequestNumber;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Seminars.Modification.Queries.GetByRequestNumber;

public class GetSeminarModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    ISeminarModificationRepository SeminarModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Seminar> SeminarRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetSeminarModificationDetailsByRequestNumberQuery, SeminarModificationConcatedModel>
{
    public async Task<SeminarModificationConcatedModel> Handle(
        GetSeminarModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var SeminarModification = await SeminarModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var Seminar = (
            await SeminarRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();

        var SeminarInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == Seminar.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var SeminarModificationModel = mapper.Map<SeminarModificationConcatedModel>(SeminarModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            SeminarModificationModel.AssigneeName = inbox.EmployeeNameEn;
            SeminarModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        SeminarModificationModel.DurationDays =
            SeminarModification.IssueDateGregorian.HasValue() && SeminarModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (SeminarModification.DueDateGregorian.Date - SeminarModification.IssueDateGregorian.Date).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i => i.FKRequestId == SeminarModificationModel.RequestNumber)
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        SeminarModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        SeminarModificationModel.StatusNameAr = inbox.StatusNameAr;

        SeminarModificationModel.StatusNameEn = inbox.StatusNameEn;
        var inboxStatus = (ApplicationRequestStatus)inbox.FKStatusId;

        var shouldForceUnderProcessing =
            inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
            || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
            || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
            || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
            || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
            || inboxStatus == ApplicationRequestStatus.UnderProcessing
            || inboxStatus == ApplicationRequestStatus.ReturnedForModification;
        if (
            RoleNames
                .RoleRank.Select(x => x.Key)
                .Intersect(RoleNames.GetRolNamesByIds(userContext.RoleIds.Value.ToList()))
                .Any()
        ) //not applicant
        {
            SeminarModificationModel.StatusNameAr = inbox.StatusNameAr;
            SeminarModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            SeminarModificationModel.StatusNameAr = "قيد الدراسة";
            SeminarModificationModel.StatusNameEn = "Under Processing";
        }

        SeminarModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(SeminarModification);
        SeminarModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(SeminarModification);
        SeminarModificationModel.ServiceNameAr = SeminarModification.Service.NameAr;
        SeminarModificationModel.ServiceNameEn = SeminarModification.Service.Name;

        SeminarModificationModel.SummitPlace = mapper.Map<SeminarModificationPlaceModel>(SeminarModification);
        SeminarModificationModel.SummitDate = mapper.Map<SummitDateModel>(SeminarModification);

        SeminarModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            SeminarModification
        );

        SeminarModificationModel.LocalAttendeesNumber = Seminar.LocalAttendeesNumber;
        SeminarModificationModel.InternationalAttendeesNumber = Seminar.InternationalAttendeesNumber;

        SeminarModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        SeminarModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(Seminar);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            SeminarModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        SeminarModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        SeminarModificationModel.ParentApplicationNumber = SeminarInbox?.ApplicationNumber;
        SeminarModificationModel.SummitDetails.StatusNameAr = SeminarInbox?.StatusNameAr;
        SeminarModificationModel.SummitDetails.StatusNameEn = SeminarInbox?.StatusNameAr;
        SeminarModificationModel.SummitDetails.StatusNameEn = SeminarInbox?.StatusNameAr;
        SeminarModificationModel.SummitDetails.CityNameAr = SeminarInbox?.CityAr;
        SeminarModificationModel.SummitDetails.CityNameEn = SeminarInbox?.CityEn;
        SeminarModificationModel.SummitDetails.ServiceNameAr = SeminarInbox?.ServiceNameAr;
        SeminarModificationModel.SummitDetails.ServiceNameEn = SeminarInbox?.ServiceNameAr;
        SeminarModificationModel.SummitDetails.EntityAr = SeminarInbox?.EntityAr;
        SeminarModificationModel.SummitDetails.EntityEn = SeminarInbox?.EntityEn;
        SeminarModificationModel.SummitDetails.LicenceNumber = SeminarInbox?.LicenceNumber ?? 0;
        SeminarModificationModel.SummitDetails.LocationNameAr = Seminar.Location?.NameAr;
        SeminarModificationModel.SummitDetails.LocationNameEn = Seminar.Location?.NameEn;
        SeminarModificationModel.SummitDetails.LocationId = Seminar.Location?.Id;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        SeminarModificationModel.SummitDetails.EntityNameAr = entityName.NameAr;
        SeminarModificationModel.SummitDetails.EntityNameEn = entityName.NameEn;

        return SeminarModificationModel;
    }
}
