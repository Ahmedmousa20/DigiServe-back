using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Extensions;
using core.Models.Payments;
using core.Models.services;
using core.Models.Services.RequestActionLogs;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.Modification;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetDetailsByRequestNumber;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.AccompanyingCommercials.Modification.Queries.GetByRequestNumber;

public class GetAccompanyingCommercialModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    IAccompanyingCommercialModificationRepository AccompanyingCommercialModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<AccompanyingCommercial> AccompanyingCommercialRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IUserContext userContext,
    IRequestActionLogRepository requestActionLogRepository,
    IApplicationRequestSharedService applicationRequestSharedService
)
    : IRequestHandler<
        GetAccompanyingCommercialModificationDetailsByRequestNumberQuery,
        AccompanyingCommercialModificationConcatedModel
    >
{
    public async Task<AccompanyingCommercialModificationConcatedModel> Handle(
        GetAccompanyingCommercialModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercialModification = await AccompanyingCommercialModificationRepository.GetByRequestNumber(
            request.requestNumber
        );

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        if (AccompanyingCommercialModification is null || inbox is null)
            throw new KeyNotFoundException($"Request {request.requestNumber} not found.");

        var AccompanyingCommercial = (
            await AccompanyingCommercialRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();

        if (AccompanyingCommercial is null)
            throw new KeyNotFoundException($"Parent request {inbox.ParentRequestNumber} not found.");

        var AccompanyingCommercialInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == AccompanyingCommercial.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var AccompanyingCommercialModificationModel = mapper.Map<AccompanyingCommercialModificationConcatedModel>(
            AccompanyingCommercialModification
        );

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            AccompanyingCommercialModificationModel.AssigneeName = inbox.EmployeeNameEn;
            AccompanyingCommercialModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        AccompanyingCommercialModificationModel.DurationDays =
            AccompanyingCommercialModification.IssueDateGregorian.HasValue()
            && AccompanyingCommercialModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        AccompanyingCommercialModification.DueDateGregorian.Date
                        - AccompanyingCommercialModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == AccompanyingCommercialModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        AccompanyingCommercialModificationModel.Invoice =
            latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        AccompanyingCommercialModificationModel.StatusNameAr = inbox.StatusNameAr;

        AccompanyingCommercialModificationModel.StatusNameEn = inbox.StatusNameEn;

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
            AccompanyingCommercialModificationModel.StatusNameAr = inbox.StatusNameAr;
            AccompanyingCommercialModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            AccompanyingCommercialModificationModel.StatusNameAr = "قيد الدراسة";
            AccompanyingCommercialModificationModel.StatusNameEn = "Under Processing";
        }

        AccompanyingCommercialModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(
            AccompanyingCommercialModification
        );
        AccompanyingCommercialModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(
            AccompanyingCommercialModification
        );
        AccompanyingCommercialModificationModel.ServiceNameAr = AccompanyingCommercialModification.Service.NameAr;
        AccompanyingCommercialModificationModel.ServiceNameEn = AccompanyingCommercialModification.Service.Name;

        AccompanyingCommercialModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(
            AccompanyingCommercialModification
        );
        AccompanyingCommercialModificationModel.SummitDate = mapper.Map<SummitDateModel>(
            AccompanyingCommercialModification
        );

        AccompanyingCommercialModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            AccompanyingCommercialModification
        );

        AccompanyingCommercialModificationModel.LocalAttendeesNumber = AccompanyingCommercial.LocalAttendeesNumber;
        AccompanyingCommercialModificationModel.InternationalAttendeesNumber =
            AccompanyingCommercial.InternationalAttendeesNumber;

        AccompanyingCommercialModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        AccompanyingCommercialModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(AccompanyingCommercial);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            AccompanyingCommercialModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        AccompanyingCommercialModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        AccompanyingCommercialModificationModel.ParentApplicationNumber =
            AccompanyingCommercialInbox?.ApplicationNumber;
        AccompanyingCommercialModificationModel.SummitDetails.StatusNameAr = AccompanyingCommercialInbox?.StatusNameAr;
        AccompanyingCommercialModificationModel.SummitDetails.StatusNameEn = AccompanyingCommercialInbox?.StatusNameAr;
        AccompanyingCommercialModificationModel.SummitDetails.StatusNameEn = AccompanyingCommercialInbox?.StatusNameAr;
        AccompanyingCommercialModificationModel.SummitDetails.CityNameAr = AccompanyingCommercialInbox?.CityAr;
        AccompanyingCommercialModificationModel.SummitDetails.CityNameEn = AccompanyingCommercialInbox?.CityEn;
        AccompanyingCommercialModificationModel.SummitDetails.EntityAr = AccompanyingCommercialInbox?.EntityAr;
        AccompanyingCommercialModificationModel.SummitDetails.EntityEn = AccompanyingCommercialInbox?.EntityEn;
        AccompanyingCommercialModificationModel.SummitDetails.ServiceNameAr =
            AccompanyingCommercialInbox?.ServiceNameAr;
        AccompanyingCommercialModificationModel.SummitDetails.ServiceNameEn =
            AccompanyingCommercialInbox?.ServiceNameAr;
        AccompanyingCommercialModificationModel.SummitDetails.LicenceNumber =
            AccompanyingCommercialInbox?.LicenceNumber ?? 0;
        AccompanyingCommercialModificationModel.SummitDetails.LocationNameAr = AccompanyingCommercial.Location?.NameAr;
        AccompanyingCommercialModificationModel.SummitDetails.LocationNameEn = AccompanyingCommercial.Location?.NameEn;
        AccompanyingCommercialModificationModel.SummitDetails.LocationId = AccompanyingCommercial.Location?.Id;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        AccompanyingCommercialModificationModel.SummitDetails.EntityNameAr = entityName.NameAr;
        AccompanyingCommercialModificationModel.SummitDetails.EntityNameEn = entityName.NameEn;
        return AccompanyingCommercialModificationModel;
    }
}
