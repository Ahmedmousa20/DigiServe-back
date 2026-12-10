using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.Services.Meetings.Modification.ReadModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using core.Models.SharedModels;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.Meetings.Workshops.Modification;

public sealed class WorkshopModificationRepository
    : GenericRepository<WorkshopModification>,
        IWorkshopModificationRepository
{
    private readonly IUserContext userContext;

    public WorkshopModificationRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        this.userContext = userContext;
    }

    public async Task<WorkshopModificationSummaryReadModel?> GetWorkshopModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var row = await context
            .WorkshopModifications.AsNoTracking()
            .AsSingleQuery()
            .Where(x => x.RequestNumber == requestNumber)
            .Select(mod => new
            {
                Id = mod.Id,
                RequestNumber = mod.RequestNumber,
                CreationDate = mod.CreationDate,

                NameAr = mod.NameAr,
                NameEn = mod.NameEn,

                ShortName = mod.ShortName,
                EditReason = mod.EditReason,

                IssueAppointment = mod.IssueAppointment,
                DueAppointment = mod.DueAppointment,

                IssueDateGregorian = mod.IssueDateGregorian,
                DueDateGregorian = mod.DueDateGregorian,
                IssueDateHijri = mod.IssueDateHijri,
                DueDateHijri = mod.DueDateHijri,

                AmountOfRentedArea = mod.AmountOfRentedArea,
                IsDateChanged = mod.IsDateChanged,
                IsPlaceChanged = mod.IsPlaceChanged,

                BaseRequestNumber = mod.Workshop.RequestNumber,
                BaseLicenceNumber = (long?)mod.Workshop.LicenceNumber,
                BaseCreationDate = (DateTime?)mod.Workshop.CreationDate,
                BaseNameAr = mod.Workshop.NameAr,
                BaseNameEn = mod.Workshop.NameEn,
                ApplicantNameAr = mod.Workshop.LinkedAccount != null
                    ? mod.Workshop.LinkedAccount.NameAr
                    : null,
                ApplicantNameEn = mod.Workshop.LinkedAccount != null
                    ? mod.Workshop.LinkedAccount.Name
                    : null,

                OwnerName = mod.Workshop.OwnerName,
                LocalAttendeesNumber = (int?)mod.Workshop.LocalAttendeesNumber,
                InternationalAttendeesNumber = (int?)mod.Workshop.InternationalAttendeesNumber,

                BaseIssueDateGregorian = mod.Workshop.IssueDateGregorian,
                BaseDueDateGregorian = mod.Workshop.DueDateGregorian,
                BaseIssueDateHijri = mod.Workshop.IssueDateHijri,
                BaseDueDateHijri = mod.Workshop.DueDateHijri,

                BaseCityNameAr = mod.Workshop.City != null ? mod.Workshop.City.SubLookupAr : null,
                BaseCityNameEn = mod.Workshop.City != null ? mod.Workshop.City.SubLookupEn : null,
                BaseLocationId = mod.Workshop.Location != null ? (int?)mod.Workshop.Location.Id : null,
                BaseLocationNameAr = mod.Workshop.Location != null
                    ? mod.Workshop.Location.NameAr
                    : null,
                BaseLocationNameEn = mod.Workshop.Location != null
                    ? mod.Workshop.Location.NameEn
                    : null,
                BaseServiceNameAr = mod.Workshop.Service != null
                    ? mod.Workshop.Service.NameAr
                    : null,
                BaseServiceNameEn = mod.Workshop.Service != null ? mod.Workshop.Service.Name : null,

                EntityTypeNameAr = mod.Workshop.LinkedAccount != null
                && mod.Workshop.LinkedAccount.EntityType != null
                    ? mod.Workshop.LinkedAccount.EntityType.NameAr
                    : null,
                EntityTypeNameEn = mod.Workshop.LinkedAccount != null
                && mod.Workshop.LinkedAccount.EntityType != null
                    ? mod.Workshop.LinkedAccount.EntityType.Name
                    : null,

                LocationCategoryAr = mod.LocationCategory != null
                    ? mod.LocationCategory.NameAr
                    : null,
                LocationCategoryEn = mod.LocationCategory != null
                    ? mod.LocationCategory.Name
                    : null,
                RegionAr = mod.Region != null ? mod.Region.LookupAr : null,
                RegionEn = mod.Region != null ? mod.Region.LookupEn : null,
                CityAr = mod.City != null ? mod.City.SubLookupAr : null,
                CityEn = mod.City != null ? mod.City.SubLookupEn : null,
                LocationId = mod.Location != null ? (int?)mod.Location.Id : null,
                LocationNameAr = mod.Location != null ? mod.Location.NameAr : null,
                LocationNameEn = mod.Location != null ? mod.Location.NameEn : null,

                Inbox = context
                    .ApplicationInboxRequests.AsNoTracking()
                    .Where(x => x.RequestNumber == mod.RequestNumber)
                    .Select(x => new
                    {
                        x.ApplicationNumber,
                        x.EmployeeNameAr,
                        x.EmployeeNameEn,
                        x.ServiceNameAr,
                        x.ServiceNameEn,
                        x.StatusNameAr,
                        x.StatusNameEn,
                        x.FKStatusId,
                        InboxEntity = x,
                    })
                    .FirstOrDefault(),

                // ===== Inbox for base/original request =====
                BaseInbox = context
                    .ApplicationInboxRequests.AsNoTracking()
                    .Where(x => x.RequestNumber == mod.Workshop.RequestNumber)
                    .Select(x => new
                    {
                        x.ApplicationNumber,
                        x.StatusNameAr,
                        x.StatusNameEn,
                        x.FKStatusId,
                        x.LicenceNumber,
                    })
                    .FirstOrDefault(),

                LatestInvoice = context
                    .Invoices.AsNoTracking()
                    .Where(i => i.FKRequestId == mod.RequestNumber)
                    .OrderByDescending(i => i.CreationDate)
                    .Select(i => new InvoiceModel
                    {
                        Id = i.Id,
                        FKRequestId = i.FKRequestId,
                        InvoiceNumber = i.InvoiceNumber,
                        IsPaid = i.IsPaid,
                        Amount = i.Amount,
                        AmountDue = i.AmountDue ?? 0m,
                        PaymentDate = i.PaymentDate,
                        DueDate = i.DueDate ?? DateTime.MinValue,
                        ExpiryDate = i.ExpiryDate ?? DateTime.MinValue,
                        FkBankId = i.FkBankId,
                        Note = i.Note,
                        InvoiceAccount = i.InvoiceAccount,
                    })
                    .FirstOrDefault(),

                Halls = mod
                    .WorkshopModificationHalls.Select(h => new MeetingRequestHallSummaryReadModel
                    {
                        HallNameAr = h.Hall != null ? h.Hall.NameAr : null,
                        HallName = h.Hall != null ? h.Hall.NameEn : null,
                        Capacity = h.Hall != null ? h.Hall.Capacity : 0,
                    })
                    .ToList(),

                NumberHalls = mod.WorkshopModificationHalls.Count(),

                TotalArea = mod.WorkshopModificationHalls.Select(h =>
                        h.Hall != null && h.Hall.CapabilitiesHeadquarter != null
                            ? (double?)h.Hall.CapabilitiesHeadquarter.TotalArea
                            : null
                    )
                    .FirstOrDefault()
                ?? 0d,

                DurationDays = mod.IssueDateGregorian != null && mod.DueDateGregorian != null
                    ? EF.Functions.DateDiffDay(mod.IssueDateGregorian, mod.DueDateGregorian)
                    : (int?)null,
                InformationCorrectApproval = mod.InformationCorrectApproval,
                FinancialFeesApproval = mod.FinancialFeesApproval,
                ConditionsAndTermsApproval = mod.ConditionsAndTermsApproval,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row == null)
            return null;

        var invoiceList =
            row.LatestInvoice == null
                ? new List<InvoiceModel>()
                : new List<InvoiceModel> { row.LatestInvoice };

        var roleNames = userContext.RoleIds.Exist
            ? userContext.RoleIds.Value.ToList()
            : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        var shouldForceUnderProcessing = false;
        if (row.Inbox != null)
        {
            var inboxStatus = (ApplicationRequestStatus)row.Inbox.FKStatusId;

            shouldForceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
                || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
                || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
                || inboxStatus == ApplicationRequestStatus.ReturnedForModification;
        }

        return new WorkshopModificationSummaryReadModel
        {
            Id = (int)row.Id,
            RequestNumber = row.BaseRequestNumber ?? string.Empty,
            LicenceNumber = row.BaseLicenceNumber ?? 0,

            BaseRequest = new ModificationBaseRequestReadModel
            {
                RequestNumber = row.RequestNumber,
                ApplicationNumber = row.BaseInbox?.ApplicationNumber ?? string.Empty,
                LicenceNumber = row.BaseInbox?.LicenceNumber ?? 0,

                ApplicantNameAr = row.ApplicantNameAr ?? string.Empty,
                ApplicantName = row.ApplicantNameEn ?? string.Empty,

                MeetingRequestStatusNameAr = row.BaseInbox?.StatusNameAr,
                MeetingRequestStatusName = row.BaseInbox?.StatusNameEn,
                FkStatusId = row.BaseInbox?.FKStatusId,

                CreationDate = row.BaseCreationDate ?? DateTime.MinValue,

                CityNameAr = row.BaseCityNameAr ?? string.Empty,
                CityName = row.BaseCityNameEn ?? string.Empty,
                LocationId = row.BaseLocationId,
                LocationNameAr = row.BaseLocationNameAr ?? string.Empty,
                LocationName = row.BaseLocationNameEn ?? string.Empty,

                ServiceNameAr = row.BaseServiceNameAr ?? string.Empty,
                ServiceName = row.BaseServiceNameEn ?? string.Empty,

                EntityTypeNameAr = row.EntityTypeNameAr ?? string.Empty,
                EntityTypeName = row.EntityTypeNameEn ?? string.Empty,

                OwnerName = row.OwnerName ?? string.Empty,
                LocalAttendeesNumber = row.LocalAttendeesNumber ?? 0,
                InternationalAttendeesNumber = row.InternationalAttendeesNumber ?? 0,

                IssueDateGregorian = row.BaseIssueDateGregorian,
                DueDateGregorian = row.BaseDueDateGregorian,
                IssueDateHijri = row.BaseIssueDateHijri ?? string.Empty,
                DueDateHijri = row.BaseDueDateHijri ?? string.Empty,
                NameAr = row.BaseNameAr ?? string.Empty,
                NameEn = row.BaseNameEn ?? string.Empty,

                Invoice = invoiceList,
            },

            Modification = new MeetingModificationReadModel
            {
                Id = row.Id,
                RequestNumber = row.RequestNumber,
                ApplicationNumber = row.Inbox?.ApplicationNumber ?? string.Empty,

                NameAr = row.NameAr ?? string.Empty,
                NameEn = row.NameEn ?? string.Empty,
                ShortName = row.ShortName ?? string.Empty,
                EditReason = row.EditReason ?? string.Empty,

                IssueAppointment = row.IssueAppointment,
                DueAppointment = row.DueAppointment,
                CreationDate = row.CreationDate,

                IssueDateGregorian = row.IssueDateGregorian,
                DueDateGregorian = row.DueDateGregorian,
                IssueDateHijri = row.IssueDateHijri ?? string.Empty,
                DueDateHijri = row.DueDateHijri ?? string.Empty,

                DurationDays = row.DurationDays,

                AmountOfRentedArea = row.AmountOfRentedArea,

                LocationCategory = new LookupModel
                {
                    LookupAr = row.LocationCategoryAr,
                    LookupEn = row.LocationCategoryEn,
                },
                Region = new LookupModel { LookupAr = row.RegionAr, LookupEn = row.RegionEn },
                City = new SubLookupModel { SubLookupAr = row.CityAr, SubLookupEn = row.CityEn },
                LocationId = row.LocationId,
                Location = new CapabilitiesHeadquarter
                {
                    Id = row.LocationId ?? 0,
                    NameAr = row.LocationNameAr,
                    NameEn = row.LocationNameEn,
                },

                EmployeeNameAr = row.Inbox?.EmployeeNameAr,
                EmployeeName = row.Inbox?.EmployeeNameEn,

                StatusId =
                    row.Inbox == null
                        ? null
                        : (
                            isInternalUser
                                ? row.Inbox.FKStatusId
                                : (
                                    shouldForceUnderProcessing
                                        ? (int)ApplicationRequestStatus.UnderProcessing
                                        : row.Inbox.FKStatusId
                                )
                        ),
                StatusNameAr =
                    row.Inbox == null
                        ? null
                        : (
                            isInternalUser
                                ? row.Inbox.StatusNameAr
                                : (
                                    shouldForceUnderProcessing
                                        ? "قيد الدراسة"
                                        : row.Inbox.StatusNameAr
                                )
                        ),
                StatusName =
                    row.Inbox == null
                        ? null
                        : (
                            isInternalUser
                                ? row.Inbox.StatusNameEn
                                : (
                                    shouldForceUnderProcessing
                                        ? "Under Processing"
                                        : row.Inbox.StatusNameEn
                                )
                        ),

                ServiceNameAr = row.Inbox?.ServiceNameAr,
                ServiceName = row.Inbox?.ServiceNameEn,

                BaseStatusNameAr = row.BaseInbox?.StatusNameAr,
                BaseStatusName = row.BaseInbox?.StatusNameEn,
                BaseStatusId = row.BaseInbox?.FKStatusId,

                BaseCityNameAr = row.BaseCityNameAr,
                BaseCityName = row.BaseCityNameEn,
                BaseLocationNameAr = row.BaseLocationNameAr,
                BaseLocationName = row.BaseLocationNameEn,

                NumberHalls = row.NumberHalls,
                TotalArea = row.TotalArea,
                Halls = row.Halls,
                IsDateChanged = row.IsDateChanged,
                IsPlaceChanged = row.IsPlaceChanged,

                ApplicationInbox = row.Inbox?.InboxEntity,
                Invoice = invoiceList,
                InformationCorrectApproval = row.InformationCorrectApproval,
                FinancialFeesApproval = row.FinancialFeesApproval,
                ConditionsAndTermsApproval = row.ConditionsAndTermsApproval,
            },
        };
    }

    /// <summary>
    /// Retrieves workshop venue and modification-related information
    /// for updating employee modification details.
    /// </summary>
    /// <param name="id">Workshop ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see cref="UpdateEmployeeModification"/> object if found; otherwise null.</returns>
    public async Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<Workshop>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new UpdateEmployeeModification
            {
                // --- Dates (Gregorian/Hijri) ---
                IssueDateGregorian = x.IssueDateGregorian,
                DueDateGregorian = x.DueDateGregorian,
                IssueAppointment = x.IssueAppointment,
                DueAppointment = x.DueAppointment,

                // --- Permanent venue (IDs) ---
                FKRegionId = x.FKRegionId,
                FKCityId = x.FKCityId,
                FKLocationCategoryId = x.FKLocationCategoryId,
                FKLocationId = x.FKLocationId,
                DisplayAreasCount = x.NumberRegions,
                RentedArea = x.AmountOfRentedArea,

                // --- Halls ---
                HallIds = x.Halls.Select(h => h.FKHallId).ToList(),

                // --- Misc / descriptive fields ---
                NumberRegions = (int?)x.NumberRegions,
                CityAr = x.City != null ? x.City.SubLookupAr : null,
                CityEn = x.City != null ? x.City.SubLookupEn : null,
                HostPlaceAr = x.Location != null ? x.Location.NameAr : null,
                HostPlaceEn = x.Location != null ? x.Location.NameEn : null,
                EntityShortName = x.ShortName,
                EntityNameAr = x.NameAr,
                EntityNameEn = x.NameEn,

                // --- File references ---
                MunicipalApprovalUrl = x.AttachmentUrl,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<string> GetRequestNumberByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .WorkshopModifications.Where(x => x.Id == id)
            .Select(x => x.RequestNumber)
            .FirstAsync(cancellationToken);
    }

    public async Task<WorkshopModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .WorkshopModifications.Include(x => x.WorkshopModificationHalls)
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Region)
            .Include(x => x.Workshop)
            .ThenInclude(x => x.Halls)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public async Task<WorkshopModification> GetByRequestNumberForPreviewAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .WorkshopModifications.AsNoTracking()
            .Include(x => x.WorkshopModificationHalls)
            .Include(x => x.Workshop)
            .ThenInclude(x => x.Halls)
            .Include(x => x.City)
            .Include(x => x.Region)
            .Include(x => x.Location)
            .Include(x => x.LocationCategory)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public async Task<WorkshopModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .WorkshopModifications.AsNoTracking()
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.WorkshopModificationHalls)
            .Include(x => x.Workshop)
            .FirstAsync(x => x.RequestNumber == requestNumber);

    public async Task<WorkshopModification> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.WorkshopModifications.FirstAsync(x => x.RequestNumber == requestNumber);
}
