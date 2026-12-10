using AutoMapper;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetById;

public class Modify(
    ApplicationDBContext context,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper
) : IRequestHandler<GetInformativeByIdQuery, InformativeDetailsModel>
{
    public async Task<InformativeDetailsModel> Handle(
        GetInformativeByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var entity = await context
            .Set<Informative>()
            .Where(x => x.Id == request.id)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.ProductServiceType)
            .Include(x => x.InformativeTargetGroups)
            .ThenInclude(u => u.TargetGroup)
            .Include(x => x.InformativePaymentMethods)
            .ThenInclude(u => u.PaymentMethod)
            .Include(x => x.InformativeMediaCoverageLevels)
            .Include(x => x.Halls)
            .ThenInclude(u => u.Hall)
            .Include(x => x.EventManager)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Nationality)
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
            return null;
        var inbox = await context
            .Set<ApplicationInboxRequest>()
            .Where(i => i.RequestNumber == entity.RequestNumber)
            .Include(x => x.Status)
            .FirstOrDefaultAsync(cancellationToken);

        var inv = await context
            .Invoices.AsNoTracking()
            .Where(x => x.FKRequestId == entity.RequestNumber)
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefaultAsync(cancellationToken);

        var files = (
            await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == entity.RequestNumber)
        ).ToList();

        var model = mapper.Map<InformativeDetailsModel>(entity);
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
        model.StatusNameEn = inbox.StatusNameEn;
        model.StatusNameAr = inbox.StatusNameAr;
        model.FkStatusId = inbox.FKStatusId;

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

        return model;
    }
}
