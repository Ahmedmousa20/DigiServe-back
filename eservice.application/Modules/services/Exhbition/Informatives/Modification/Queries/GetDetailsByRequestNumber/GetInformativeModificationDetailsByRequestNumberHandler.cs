using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Extensions;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Informatives.Modification;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.Exhibition.Modification;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.Exhbition.Informatives.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Informatives.Modification.Queries.GetByRequestNumber;

public class GetInformativeModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    IInformativeModificationRepository InformativeModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Informative> InformativeRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetInformativeModificationDetailsByRequestNumberQuery, InformativeModificationConcatedModel>
{
    public async Task<InformativeModificationConcatedModel> Handle(
        GetInformativeModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var InformativeModification = await InformativeModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var Informative = (
            await InformativeRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();

        var InformativeInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == Informative.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var InformativeModificationModel = mapper.Map<InformativeModificationConcatedModel>(InformativeModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            InformativeModificationModel.AssigneeName = inbox.EmployeeNameEn;
            InformativeModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        InformativeModificationModel.DurationDays =
            InformativeModification.IssueDateGregorian.HasValue()
            && InformativeModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        InformativeModification.DueDateGregorian.Date - InformativeModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == InformativeModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        InformativeModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        InformativeModificationModel.StatusNameAr = inbox.StatusNameAr;

        InformativeModificationModel.StatusNameEn = inbox.StatusNameEn;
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
            InformativeModificationModel.StatusNameAr = inbox.StatusNameAr;
            InformativeModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            InformativeModificationModel.StatusNameAr = "قيد الدراسة";
            InformativeModificationModel.StatusNameEn = "Under Processing";
        }

        InformativeModificationModel.Declaration = mapper.Map<ExhibitionDeclarationModel>(InformativeModification);
        InformativeModificationModel.InformativeModifyReason = mapper.Map<ExhibitionReasonModificationModel>(
            InformativeModification
        );
        InformativeModificationModel.ServiceNameAr = InformativeModification.Service.NameAr;
        InformativeModificationModel.ServiceNameEn = InformativeModification.Service.Name;

        InformativeModificationModel.InformativePlace = mapper.Map<InformativeModificationPlaceModel>(
            InformativeModification
        );
        InformativeModificationModel.InformativeDate = mapper.Map<InformativeDateModel>(InformativeModification);

        InformativeModificationModel.InformativeModifyToggle = mapper.Map<InformativeModificationModifiyToggelModel>(
            InformativeModification
        );

        InformativeModificationModel.LocalAttendeesNumber = Informative.LocalAttendeesNumber;
        InformativeModificationModel.InternationalAttendeesNumber = Informative.InternationalAttendeesNumber;

        InformativeModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        InformativeModificationModel.Informative = mapper.Map<InformativeDetailsModel>(Informative);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            InformativeModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        InformativeModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        InformativeModificationModel.ParentApplicationNumber = InformativeInbox?.ApplicationNumber;
        InformativeModificationModel.Informative.StatusNameAr = InformativeInbox?.StatusNameAr;
        InformativeModificationModel.Informative.StatusNameEn = InformativeInbox?.StatusNameAr;
        InformativeModificationModel.Informative.StatusNameEn = InformativeInbox?.StatusNameAr;
        InformativeModificationModel.Informative.CityNameAr = InformativeInbox?.CityAr;
        InformativeModificationModel.Informative.CityNameEn = InformativeInbox?.CityEn;
        InformativeModificationModel.Informative.ServiceNameAr = InformativeInbox?.ServiceNameAr;
        InformativeModificationModel.Informative.ServiceNameEn = InformativeInbox?.ServiceNameAr;
        InformativeModificationModel.Informative.EntityAr = InformativeInbox?.EntityAr;
        InformativeModificationModel.Informative.EntityEn = InformativeInbox?.EntityEn;
        InformativeModificationModel.Informative.LocationNameAr = Informative.Location?.NameAr;
        InformativeModificationModel.Informative.LocationNameEn = Informative.Location?.NameEn;
        InformativeModificationModel.LocationNameAr = InformativeModification?.Location?.NameAr;
        InformativeModificationModel.LocationNameEn = InformativeModification?.Location?.NameEn;
        InformativeModificationModel.Informative.LocationId = Informative.Location?.Id;
        InformativeModificationModel.LocationId = InformativeModification?.Location?.Id;
        InformativeModificationModel.Informative.LicenceNumber = InformativeInbox.LicenceNumber;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        InformativeModificationModel.EntityNameAr = entityName.NameAr;
        InformativeModificationModel.EntityNameEn = entityName.NameEn;
        return InformativeModificationModel;
    }
}
