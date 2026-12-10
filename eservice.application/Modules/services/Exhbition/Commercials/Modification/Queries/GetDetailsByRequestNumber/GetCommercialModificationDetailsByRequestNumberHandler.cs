using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Extensions;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.Exhbition.Commercials.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Commercials.Modification.Queries.GetByRequestNumber;

public class GetCommercialModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    ICommercialModificationRepository commercialModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Commercial> commercialRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetCommercialModificationDetailsByRequestNumberQuery, CommercialModificationConcatedModel>
{
    public async Task<CommercialModificationConcatedModel> Handle(
        GetCommercialModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var CommercialModification = await commercialModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var commercial = (
            await commercialRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();

        var commercialInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == commercial.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var CommercialModificationModel = mapper.Map<CommercialModificationConcatedModel>(CommercialModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            CommercialModificationModel.AssigneeName = inbox.EmployeeNameEn;
            CommercialModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        CommercialModificationModel.DurationDays =
            CommercialModification.IssueDateGregorian.HasValue() && CommercialModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        CommercialModification.DueDateGregorian.Date - CommercialModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == CommercialModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        CommercialModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        CommercialModificationModel.StatusNameAr = inbox.StatusNameAr;

        CommercialModificationModel.StatusNameEn = inbox.StatusNameEn;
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
            CommercialModificationModel.StatusNameAr = inbox.StatusNameAr;
            CommercialModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            CommercialModificationModel.StatusNameAr = "قيد الدراسة";
            CommercialModificationModel.StatusNameEn = "Under Processing";
        }

        CommercialModificationModel.Declaration = mapper.Map<ExhibitionDeclarationModel>(CommercialModification);
        CommercialModificationModel.CommercialModifyReason = mapper.Map<ExhibitionReasonModificationModel>(
            CommercialModification
        );
        CommercialModificationModel.ServiceNameAr = CommercialModification.Service.NameAr;
        CommercialModificationModel.ServiceNameEn = CommercialModification.Service.Name;

        CommercialModificationModel.CommercialPlace = mapper.Map<CommercialModificationPlaceModel>(
            CommercialModification
        );
        CommercialModificationModel.CommercialDate = mapper.Map<CommercialDateModel>(CommercialModification);

        CommercialModificationModel.CommercialModifyToggle = mapper.Map<CommercialModificationModifiyToggelModel>(
            CommercialModification
        );

        CommercialModificationModel.LocalAttendeesNumber = commercial.LocalAttendeesNumber;
        CommercialModificationModel.InternationalAttendeesNumber = commercial.InternationalAttendeesNumber;

        CommercialModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        CommercialModificationModel.Commercial = mapper.Map<CommercialDetailsModel>(commercial);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            CommercialModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        CommercialModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        CommercialModificationModel.ParentApplicationNumber = commercialInbox?.ApplicationNumber;
        CommercialModificationModel.Commercial.StatusNameAr = commercialInbox?.StatusNameAr;
        CommercialModificationModel.Commercial.StatusNameEn = commercialInbox?.StatusNameAr;
        CommercialModificationModel.Commercial.StatusNameEn = commercialInbox?.StatusNameAr;
        CommercialModificationModel.Commercial.CityNameAr = commercialInbox?.CityAr;
        CommercialModificationModel.Commercial.CityNameEn = commercialInbox?.CityEn;
        CommercialModificationModel.Commercial.ServiceNameAr = commercialInbox?.ServiceNameAr;
        CommercialModificationModel.Commercial.ServiceNameEn = commercialInbox?.ServiceNameAr;
        CommercialModificationModel.Commercial.EntityAr = commercialInbox?.EntityAr;
        CommercialModificationModel.Commercial.EntityEn = commercialInbox?.EntityEn;
        CommercialModificationModel.Commercial.LocationNameAr = commercial.Location?.NameAr;
        CommercialModificationModel.Commercial.LocationNameEn = commercial.Location?.NameEn;
        CommercialModificationModel.LocationNameAr = CommercialModification?.Location?.NameAr;
        CommercialModificationModel.LocationNameEn = CommercialModification?.Location?.NameEn;
        CommercialModificationModel.Commercial.LocationId = commercial.Location?.Id;
        CommercialModificationModel.LocationId = CommercialModification?.Location?.Id;
        CommercialModificationModel.Commercial.LicenceNumber = commercialInbox.LicenceNumber;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        CommercialModificationModel.EntityNameAr = entityName.NameAr;
        CommercialModificationModel.EntityNameEn = entityName.NameEn;
        return CommercialModificationModel;
    }
}
