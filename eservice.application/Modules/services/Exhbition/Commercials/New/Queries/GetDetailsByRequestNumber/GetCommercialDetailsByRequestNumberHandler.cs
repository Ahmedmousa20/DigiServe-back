using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Exhbition.Commercials.New;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.ServicesCalenders.Shared;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Commercials.New.Queries.GetDetailsByRequestNumber;

public class GetCommercialDetailsByRequestNumberHandler(
    ApplicationDBContext context,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IUserContext userContext,
    ICommercialRepository commercialRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IEventReportRepository eventReportRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetCommercialDetailsByRequestNumberQuery, CommercialDetailsModel>
{
    public async Task<CommercialDetailsModel> Handle(
        GetCommercialDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var entity = await commercialRepository.getDetailsByRequestNumber(request.RequestNumber, cancellationToken);

        if (entity == null)
            return null;

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == entity.RequestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var inv = (await invoiceRepository.FindByConditionAsync(i => i.FKRequestId == entity.RequestNumber))
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        //var RelatedRequests = await context
        //    .ApplicationInboxRequests.AsNoTracking()
        //    .Where(x => x.ParentRequestNumber == entity.RequestNumber)
        //    .OrderByDescending(x => x.CreationDate)
        //    .Select(x => new core.Models.Services.RelatedRequestsModel
        //    {
        //        Id = x.Id,
        //        RequestNumber = x.RequestNumber,
        //        StatusNameAr = x.StatusNameAr,
        //        StatusNameEn = x.StatusNameEn,
        //        ProcessNameAr = x.ProcessNameAr,
        //        ProcessNameEn = x.ProcessNameEn,
        //        CreationDate = x.CreationDate,
        //        FKStatusId = x.FKStatusId,
        //    })
        //    .ToListAsync(cancellationToken);

        var RelatedRequests = (
            await applicationInboxRequestRepository.FindByConditionAsync(i =>
                i.ParentRequestNumber == entity.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .Select(x => new core.Models.Services.RelatedRequestsModel
            {
                Id = x.Id,
                RequestNumber = x.RequestNumber,
                StatusNameAr = x.StatusNameAr,
                StatusNameEn = x.StatusNameEn,
                ProcessNameAr = x.ProcessNameAr,
                ProcessNameEn = x.ProcessNameEn,
                CreationDate = x.CreationDate,
                FKStatusId = x.FKStatusId,
                ApplicationNumber = x.ApplicationNumber,
                FKServiceId = x.FKServiceId,
                ProcessId = x.ProcessId,
            })
            .ToList();

        var report = await eventReportRepository.GetRequestReport(entity.RequestNumber, cancellationToken);
        if (report is not null)
        {
            RelatedRequests.Add(report);
        }

        var files = (
            await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == entity.RequestNumber)
        ).ToList();

        var model = mapper.Map<CommercialDetailsModel>(entity);
        model.CityNameAr = entity.CityObject.SubLookupAr;
        model.CityNameEn = entity.CityObject.SubLookupEn;
        model.RegionNameAr = entity.RegionObject.LookupAr;
        model.RegionNameEn = entity.RegionObject.LookupEn;
        model.SiteClassification = entity.LocationCategory?.NameAr;
        model.TotalDays = (int)(entity.DueDateGregorian - entity.IssueDateGregorian).TotalDays;
        model.LicenseTypeAr = entity.Service?.NameAr;
        model.LicenseTypeEn = entity.Service?.Name;
        model.OwnerName = entity.EventManager?.FullNameAr;
        model.TimeFrom = entity.TimeFrom;
        model.TimeTo = entity.TimeTo;
        model.RegionNameAr = entity.RegionObject.LookupAr;
        model.RegionNameEn = entity.RegionObject.LookupEn;
        model.SiteClassification = entity.LocationCategory?.NameAr;
        model.ServiceAttachments = files;
        model.GroupName = entity.GroupName;
        //Inbox Data
        model.ApplicationInbox = inbox;
        model.InboxCreationDate = inbox.CreationDate;
        model.InboxIssueDate = inbox.IssueDateGregorian;
        model.EntityEn = inbox.EntityEn;
        model.EntityAr = inbox.EntityAr;
        model.ServiceNameEn = inbox.ServiceNameEn;
        model.EmployeeNameEn = inbox.EmployeeNameEn;
        model.EmployeeNameAr = inbox.EmployeeNameAr;
        model.ManagerLicenceNameEn = inbox.ManagerLicenceNameEn;
        model.ManagerLicenceNameAr = inbox.ManagerLicenceNameAr;
        model.ServiceNameAr = inbox.ServiceNameAr;
        model.ProcessInstanceId = inbox.ProcessInstanceId;
        model.HostPlaceEn = inbox.HostPlaceEn;
        model.HostPlaceAr = inbox.HostPlaceAr;
        //model.StatusNameEn = inbox.StatusNameEn;
        //model.StatusNameAr = inbox.StatusNameAr;
        /////////////////////
        var underProcessingStatusId = (int)ApplicationRequestStatus.UnderProcessing;
        var inboxStatus = (ApplicationRequestStatus)inbox.FKStatusId;
        var resultFkStatusId = 0;

        var shouldForceUnderProcessing =
            inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
            || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
            || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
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
            model.FkStatusId = (int)inboxStatus;
            model.StatusNameAr = inbox.StatusNameAr;
            model.StatusNameEn = inbox.StatusNameEn;
        }
        else if (shouldForceUnderProcessing)
        {
            model.FkStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            // set the name for UnderProcessing
            model.StatusNameAr = "قيد الدراسة";
            model.StatusNameEn = "Under Processing";
        }
        else if (inboxStatus == ApplicationRequestStatus.LicenseIssued)
        {
            model.StatusNameAr = inbox.StatusNameAr;
            model.StatusNameEn = inbox.StatusNameEn;
        }
        else
        {
            model.StatusNameAr = inbox.StatusNameAr;
            model.StatusNameEn = inbox.StatusNameEn;
        }
        model.FkStatusId = inbox.FKStatusId;
        //// RelatedRequests
        model.RelatedRequests = RelatedRequests.Count == 0 ? null : RelatedRequests;

        model.Invoice =
            inv == null
                ? null
                : new core.Models.Payments.InvoiceModel
                {
                    InvoiceAccount = inv.InvoiceAccount,
                    InvoiceNumber = inv.InvoiceNumber,
                    IsPaid = inv.IsPaid,
                    Amount = inv.Amount,
                    AmountDue = inv.AmountDue ?? 0m,
                    PaymentDate = inv.PaymentDate,
                    DueDate = inv.DueDate ?? DateTime.MinValue,
                    ExpiryDate = inv.ExpiryDate ?? DateTime.MinValue,
                    FkBankId = inv.FkBankId,
                    Note = inv.Note,
                    FKRequestId = inv.FKRequestId,
                    ServiceType = inv.ServiceType,
                    Id = inv.Id,
                };

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            entity.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        model.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        model.EntityNameAr = entityName.NameAr;
        model.EntityNameEn = entityName.NameEn;

        // مستندات تقويم البوابة الإلكترونية: وجودها يعني أن الطلب سبق أن قدّم
        // طلب إظهار الفعالية على التقويم، وعندها يُعرض التبويب للقراءة فقط.
        var calenderDocs = await servicesCalenderReader.GetDocsAsync(entity.RequestNumber, cancellationToken);
        model.HasCalenderRequest = calenderDocs.Count > 0;
        model.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;

        return model;
    }
}
