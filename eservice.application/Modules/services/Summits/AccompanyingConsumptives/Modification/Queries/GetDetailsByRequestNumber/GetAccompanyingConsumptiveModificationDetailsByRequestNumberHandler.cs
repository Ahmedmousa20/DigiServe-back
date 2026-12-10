using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Extensions;
using core.Models.Payments;
using core.Models.services;
using core.Models.Services.RequestActionLogs;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.Modification;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetDetailsByRequestNumber;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.AccompanyingConsumptives.Modification.Queries.GetByRequestNumber;

public class GetAccompanyingConsumptiveModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    IAccompanyingConsumptiveModificationRepository AccompanyingConsumptiveModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IUserContext userContext,
    IRequestActionLogRepository requestActionLogRepository,
    IApplicationRequestSharedService applicationRequestSharedService
)
    : IRequestHandler<
        GetAccompanyingConsumptiveModificationDetailsByRequestNumberQuery,
        AccompanyingConsumptiveModificationConcatedModel
    >
{
    public async Task<AccompanyingConsumptiveModificationConcatedModel> Handle(
        GetAccompanyingConsumptiveModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingConsumptiveModification =
            await AccompanyingConsumptiveModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var AccompanyingConsumptive = (
            await AccompanyingConsumptiveRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject
            )
        ).FirstOrDefault();

        var AccompanyingConsumptiveInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == AccompanyingConsumptive.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var AccompanyingConsumptiveModificationModel = mapper.Map<AccompanyingConsumptiveModificationConcatedModel>(
            AccompanyingConsumptiveModification
        );

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            AccompanyingConsumptiveModificationModel.AssigneeName = inbox.EmployeeNameEn;
            AccompanyingConsumptiveModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        AccompanyingConsumptiveModificationModel.DurationDays =
            AccompanyingConsumptiveModification.IssueDateGregorian.HasValue()
            && AccompanyingConsumptiveModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        AccompanyingConsumptiveModification.DueDateGregorian.Date
                        - AccompanyingConsumptiveModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == AccompanyingConsumptiveModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        AccompanyingConsumptiveModificationModel.Invoice =
            latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        AccompanyingConsumptiveModificationModel.StatusNameAr = inbox.StatusNameAr;

        AccompanyingConsumptiveModificationModel.StatusNameEn = inbox.StatusNameEn;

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
            AccompanyingConsumptiveModificationModel.StatusNameAr = inbox.StatusNameAr;
            AccompanyingConsumptiveModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            AccompanyingConsumptiveModificationModel.StatusNameAr = "قيد الدراسة";
            AccompanyingConsumptiveModificationModel.StatusNameEn = "Under Processing";
        }

        AccompanyingConsumptiveModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(
            AccompanyingConsumptiveModification
        );
        AccompanyingConsumptiveModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(
            AccompanyingConsumptiveModification
        );
        AccompanyingConsumptiveModificationModel.ServiceNameAr = AccompanyingConsumptiveModification.Service.NameAr;
        AccompanyingConsumptiveModificationModel.ServiceNameEn = AccompanyingConsumptiveModification.Service.Name;

        AccompanyingConsumptiveModificationModel.SummitModificationPlace = mapper.Map<SummitModificationPlaceModel>(
            AccompanyingConsumptiveModification
        );
        AccompanyingConsumptiveModificationModel.SummitDate = mapper.Map<SummitDateModel>(
            AccompanyingConsumptiveModification
        );

        AccompanyingConsumptiveModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            AccompanyingConsumptiveModification
        );

        AccompanyingConsumptiveModificationModel.LocalAttendeesNumber = AccompanyingConsumptive.LocalAttendeesNumber;
        AccompanyingConsumptiveModificationModel.InternationalAttendeesNumber =
            AccompanyingConsumptive.InternationalAttendeesNumber;

        AccompanyingConsumptiveModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        AccompanyingConsumptiveModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(
            AccompanyingConsumptive
        );

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            AccompanyingConsumptiveModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        AccompanyingConsumptiveModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        AccompanyingConsumptiveModificationModel.ParentApplicationNumber =
            AccompanyingConsumptiveInbox?.ApplicationNumber;
        AccompanyingConsumptiveModificationModel.SummitDetails.StatusNameAr =
            AccompanyingConsumptiveInbox?.StatusNameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.StatusNameEn =
            AccompanyingConsumptiveInbox?.StatusNameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.StatusNameEn =
            AccompanyingConsumptiveInbox?.StatusNameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.CityNameAr = AccompanyingConsumptiveInbox?.CityAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.CityNameEn = AccompanyingConsumptiveInbox?.CityEn;
        AccompanyingConsumptiveModificationModel.SummitDetails.ServiceNameAr =
            AccompanyingConsumptiveInbox?.ServiceNameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.ServiceNameEn =
            AccompanyingConsumptiveInbox?.ServiceNameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.EntityAr = AccompanyingConsumptiveInbox?.EntityAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.EntityEn = AccompanyingConsumptiveInbox?.EntityEn;
        AccompanyingConsumptiveModificationModel.SummitDetails.LicenceNumber =
            AccompanyingConsumptiveInbox.LicenceNumber;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        AccompanyingConsumptiveModificationModel.SummitDetails.EntityNameAr = entityName.NameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.EntityNameEn = entityName.NameEn;

        return AccompanyingConsumptiveModificationModel;
    }
}
