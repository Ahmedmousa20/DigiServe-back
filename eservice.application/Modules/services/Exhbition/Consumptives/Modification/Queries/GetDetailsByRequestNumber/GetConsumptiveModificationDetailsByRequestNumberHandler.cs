using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Queries.GetByRequestNumber;

public class GetConsumptiveModificationDetailsByRequestNumberHandler(
    IMapper mapper,
    IConsumptiveModificationRepository ConsumptiveModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Consumptive> ConsumptiveRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IUserContext userContext
) : IRequestHandler<GetConsumptiveModificationDetailsByRequestNumberQuery, ConsumptiveModificationConcatedModel>
{
    public async Task<ConsumptiveModificationConcatedModel> Handle(
        GetConsumptiveModificationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var ConsumptiveModification = await ConsumptiveModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var Consumptive = (
            await ConsumptiveRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                x => x.CityObject,
                x => x.Location
            )
        ).FirstOrDefault();

        var ConsumptiveInbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == Consumptive.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        var ConsumptiveModificationModel = mapper.Map<ConsumptiveModificationConcatedModel>(ConsumptiveModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            ConsumptiveModificationModel.AssigneeName = inbox.EmployeeNameEn;
            ConsumptiveModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        ConsumptiveModificationModel.TotalDays = ConsumptiveModification.TotalDays;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == ConsumptiveModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        ConsumptiveModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        ConsumptiveModificationModel.StatusNameAr = inbox.StatusNameAr;

        ConsumptiveModificationModel.StatusNameEn = inbox.StatusNameEn;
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
            ConsumptiveModificationModel.StatusNameAr = inbox.StatusNameAr;
            ConsumptiveModificationModel.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            // set the name for UnderProcessing
            ConsumptiveModificationModel.StatusNameAr = "قيد الدراسة";
            ConsumptiveModificationModel.StatusNameEn = "Under Processing";
        }

        ConsumptiveModificationModel.Declaration = mapper.Map<ExhibitionDeclarationModel>(ConsumptiveModification);
        ConsumptiveModificationModel.ConsumptiveModifyReason = mapper.Map<ExhibitionReasonModificationModel>(
            ConsumptiveModification
        );
        ConsumptiveModificationModel.ServiceNameAr = ConsumptiveModification.Service.NameAr;
        ConsumptiveModificationModel.ServiceNameEn = ConsumptiveModification.Service.Name;

        ConsumptiveModificationModel.ConsumptivePlace = mapper.Map<ConsumptiveModificationPlaceModel>(
            ConsumptiveModification
        );
        ConsumptiveModificationModel.ConsumptiveDate = mapper.Map<ConsumptiveDateModel>(ConsumptiveModification);

        ConsumptiveModificationModel.ConsumptiveModifyToggle = mapper.Map<ConsumptiveModificationModifiyToggelModel>(
            ConsumptiveModification
        );

        ConsumptiveModificationModel.AttendeesNumber = Consumptive.AttendeesNumber;

        ConsumptiveModificationModel.Inbox = mapper.Map<ApplicantInboxRequestModel>(inbox);
        ConsumptiveModificationModel.Consumptive = mapper.Map<ConsumptiveDetailsModel>(Consumptive);

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            ConsumptiveModification.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        ConsumptiveModificationModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        ConsumptiveModificationModel.ParentApplicationNumber = ConsumptiveInbox?.ApplicationNumber;
        ConsumptiveModificationModel.Consumptive.StatusNameAr = ConsumptiveInbox?.StatusNameAr;
        ConsumptiveModificationModel.Consumptive.StatusNameEn = ConsumptiveInbox?.StatusNameAr;
        ConsumptiveModificationModel.Consumptive.StatusNameEn = ConsumptiveInbox?.StatusNameAr;
        ConsumptiveModificationModel.Consumptive.CityNameAr = ConsumptiveInbox?.CityAr;
        ConsumptiveModificationModel.Consumptive.CityNameEn = ConsumptiveInbox?.CityEn;
        ConsumptiveModificationModel.Consumptive.ServiceNameAr = ConsumptiveInbox?.ServiceNameAr;
        ConsumptiveModificationModel.Consumptive.ServiceNameEn = ConsumptiveInbox?.ServiceNameAr;
        ConsumptiveModificationModel.Consumptive.LocationNameAr = Consumptive.Location?.NameAr;
        ConsumptiveModificationModel.Consumptive.LocationNameEn = Consumptive.Location?.NameEn;
        ConsumptiveModificationModel.LocationNameAr = ConsumptiveModification?.Location?.NameAr;
        ConsumptiveModificationModel.LocationNameEn = ConsumptiveModification?.Location?.NameEn;
        ConsumptiveModificationModel.Consumptive.LocationId = Consumptive.Location?.Id;
        ConsumptiveModificationModel.LocationId = ConsumptiveModification?.Location?.Id;
        ConsumptiveModificationModel.Consumptive.LicenceNumber = ConsumptiveInbox.LicenceNumber;
        ConsumptiveModificationModel.Consumptive.EntityAr = ConsumptiveInbox?.EntityAr;
        ConsumptiveModificationModel.Consumptive.EntityEn = ConsumptiveInbox?.EntityEn;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        ConsumptiveModificationModel.EntityNameAr = entityName.NameAr;
        ConsumptiveModificationModel.EntityNameEn = entityName.NameEn;
        return ConsumptiveModificationModel;
    }
}
