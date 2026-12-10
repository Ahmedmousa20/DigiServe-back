using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.Services.Meetings.Internships.Modification.ReadModels;
using core.Models.Services.Meetings.Modification.ReadModels;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using core.Models.SharedModels;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.Meetings.Internships.Modification;

public sealed class InternshipModificationRepository
    : GenericRepository<InternshipModification>,
        IInternshipModificationRepository
{
    private readonly IUserContext _userContext;

    public InternshipModificationRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        _userContext = userContext;
    }

    public async Task<InternshipModificationSummaryReadModel?> GetInternshipModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var row = await context
            .InternshipModifications.AsNoTracking()
            .AsSingleQuery()
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.Region)
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.Nationality)
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.Gender)
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.EducationLevel)
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.City)
            .Include(x => x.Internship)
            .ThenInclude(x => x.Service)
            .Where(x => x.RequestNumber == requestNumber)
            .Select(mod => new
            {
                // ===== Modification (shared fields - NO Mod prefix) =====
                Id = mod.Id,
                RequestNumber = mod.RequestNumber,
                CreationDate = mod.CreationDate,

                IsDateChanged = mod.IsDateChanged,
                IsPlaceChanged = mod.IsPlaceChanged,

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

                // ===== Base request (original workshop) =====
                BaseRequestNumber = mod.Internship.RequestNumber,
                BaseLicenceNumber = (long?)mod.Internship.LicenceNumber,
                BaseCreationDate = (DateTime?)mod.Internship.CreationDate,

                ApplicantNameAr = mod.Internship.LinkedAccount != null ? mod.Internship.LinkedAccount.NameAr : null,
                ApplicantNameEn = mod.Internship.LinkedAccount != null ? mod.Internship.LinkedAccount.Name : null,

                OwnerName = mod.Internship.OwnerName,
                LocalAttendeesNumber = (int?)mod.Internship.LocalAttendeesNumber,
                InternationalAttendeesNumber = (int?)mod.Internship.InternationalAttendeesNumber,

                BaseIssueDateGregorian = mod.Internship.IssueDateGregorian,
                BaseDueDateGregorian = mod.Internship.DueDateGregorian,
                BaseIssueDateHijri = mod.Internship.IssueDateHijri,
                BaseDueDateHijri = mod.Internship.DueDateHijri,

                BaseCityNameAr = mod.Internship.City != null ? mod.Internship.City.SubLookupAr : null,
                BaseCityNameEn = mod.Internship.City != null ? mod.Internship.City.SubLookupEn : null,
                BaseLocationId = mod.Internship.Location != null ? (int?)mod.Internship.Location.Id : null,
                BaseLocationNameAr = mod.Internship.Location != null ? mod.Internship.Location.NameAr : null,
                BaseLocationNameEn = mod.Internship.Location != null ? mod.Internship.Location.NameEn : null,
                BaseServiceNameAr = mod.Internship.Service != null ? mod.Internship.Service.NameAr : null,
                BaseServiceNameEn = mod.Internship.Service != null ? mod.Internship.Service.Name : null,
                BaseNameAr = mod.Internship.NameAr,
                BaseNameEn = mod.Internship.NameEn,

                EntityTypeNameAr = mod.Internship.LinkedAccount != null
                && mod.Internship.LinkedAccount.EntityType != null
                    ? mod.Internship.LinkedAccount.EntityType.NameAr
                    : null,
                EntityTypeNameEn = mod.Internship.LinkedAccount != null
                && mod.Internship.LinkedAccount.EntityType != null
                    ? mod.Internship.LinkedAccount.EntityType.Name
                    : null,
                NumberRegions = mod.NumberRegions,

                // ===== Lookups shown in UI (modification itself - shared names) =====
                LocationCategoryAr = mod.LocationCategory != null ? mod.LocationCategory.NameAr : null,
                LocationCategoryEn = mod.LocationCategory != null ? mod.LocationCategory.Name : null,
                RegionAr = mod.Region != null ? mod.Region.LookupAr : null,
                RegionEn = mod.Region != null ? mod.Region.LookupEn : null,
                CityAr = mod.City != null ? mod.City.SubLookupAr : null,
                CityEn = mod.City != null ? mod.City.SubLookupEn : null,
                LocationId = mod.Location != null ? (int?)mod.Location.Id : null,
                LocationNameAr = mod.Location != null ? mod.Location.NameAr : null,
                LocationNameEn = mod.Location != null ? mod.Location.NameEn : null,
                ConditionsAndTermsApproval = mod.ConditionsAndTermsApproval,
                InformationCorrectApproval = mod.InformationCorrectApproval,
                FinancialFeesApproval = mod.FinancialFeesApproval,

                // ===== Inbox for modification request =====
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
                        x.GeneralManagerNameAr,
                        x.GeneralManagerNameEn,
                        x.ManagerLicenceNameAr,
                        x.ManagerLicenceNameEn,
                        x.EntityTypeId,
                        x.FkLinkedAccountId,
                        InboxEntity = x,
                    })
                    .FirstOrDefault(),

                // ===== Inbox for base/original request =====
                BaseInbox = context
                    .ApplicationInboxRequests.AsNoTracking()
                    .Where(x => x.RequestNumber == mod.Internship.RequestNumber)
                    .Select(x => new
                    {
                        x.ApplicationNumber,
                        x.StatusNameAr,
                        x.StatusNameEn,
                        x.FKStatusId,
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
                    .InternshipModificationHalls.Select(h => new MeetingRequestHallSummaryReadModel
                    {
                        HallNameAr = h.Hall != null ? h.Hall.NameAr : null,
                        HallName = h.Hall != null ? h.Hall.NameEn : null,
                        Capacity = h.Hall != null ? h.Hall.Capacity : 0,
                    })
                    .ToList(),

                NumberHalls = mod.InternshipModificationHalls.Count(),

                TotalArea = mod.InternshipModificationHalls.Select(h =>
                        h.Hall != null && h.Hall.CapabilitiesHeadquarter != null
                            ? (double?)h.Hall.CapabilitiesHeadquarter.TotalArea
                            : null
                    )
                    .FirstOrDefault()
                ?? 0d,

                DurationDays = mod.IssueDateGregorian != null && mod.DueDateGregorian != null
                    ? EF.Functions.DateDiffDay(mod.IssueDateGregorian, mod.DueDateGregorian)
                    : (int?)null,
                BaseCreationUser = mod.CreationUser,
                CreationUser = mod.CreationUser,
            })
            .FirstOrDefaultAsync(cancellationToken);

        var invoiceList =
            row.LatestInvoice == null ? new List<InvoiceModel>() : new List<InvoiceModel> { row.LatestInvoice };

        var roleNames = _userContext.RoleIds.Exist ? _userContext.RoleIds.Value.ToList() : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        int? modFkStatusId = row.Inbox?.FKStatusId;
        string? modStatusNameAr = row.Inbox?.StatusNameAr;
        string? modStatusNameEn = row.Inbox?.StatusNameEn;
        if (row.Inbox != null && modFkStatusId.HasValue)
        {
            var inboxStatus = (ApplicationRequestStatus)modFkStatusId.Value;

            var forceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
                || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
                || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
                || inboxStatus == ApplicationRequestStatus.ReturnedForModification;

            if (!isInternalUser && forceUnderProcessing)
            {
                modFkStatusId = (int)ApplicationRequestStatus.UnderProcessing;
                modStatusNameAr = "قيد الدراسة";
                modStatusNameEn = "Under Processing";
            }
        }

        // apply the same masking to the raw inbox entity exposed on the read model
        if (row.Inbox?.InboxEntity != null && modFkStatusId.HasValue)
        {
            row.Inbox.InboxEntity.StatusNameAr = modStatusNameAr;
            row.Inbox.InboxEntity.StatusNameEn = modStatusNameEn;
            row.Inbox.InboxEntity.FKStatusId = modFkStatusId.Value;
        }

        return new InternshipModificationSummaryReadModel
        {
            Id = (int)row.Id,
            RequestNumber = row.BaseRequestNumber ?? string.Empty,
            LicenceNumber = row.BaseLicenceNumber ?? 0,

            BaseRequest = new ModificationBaseRequestReadModel
            {
                RequestNumber = row.RequestNumber,
                ApplicationNumber = row.BaseInbox?.ApplicationNumber ?? string.Empty,
                LicenceNumber = row.BaseLicenceNumber ?? 0,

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
                CreationUser = row.BaseCreationUser,
                NameAr = row.BaseNameAr ?? string.Empty,
                NameEn = row.BaseNameEn ?? string.Empty,
                Invoice = invoiceList,
            },

            Modification = new InternshipModificationReadModel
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
                StatusNameAr = modStatusNameAr,
                StatusName = modStatusNameEn,
                StatusId = modFkStatusId,
                RequestAssigneeNameEn =
                    row.Inbox.GeneralManagerNameEn != null ? row.Inbox.GeneralManagerNameEn
                    : row.Inbox.ManagerLicenceNameEn != null
                        ? row.Inbox.ManagerLicenceNameEn != null ? row.Inbox.EmployeeNameEn
                            : null
                    : null,
                RequestAssigneeNameAr =
                    row.Inbox.GeneralManagerNameAr != null ? row.Inbox.GeneralManagerNameAr
                    : row.Inbox.ManagerLicenceNameAr != null
                        ? row.Inbox.ManagerLicenceNameAr != null ? row.Inbox.EmployeeNameAr
                            : null
                    : null,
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

                ApplicationInbox = row.Inbox?.InboxEntity,
                Invoice = invoiceList,
                IsDateChanged = row.IsDateChanged,
                IsPlaceChanged = row.IsPlaceChanged,
                MeetingRequestApprovalModel = new MeetingRequestApprovalModel()
                {
                    ConditionsAndTermsApproval = row.ConditionsAndTermsApproval,
                    InformationCorrectApproval = row.InformationCorrectApproval,
                    FinancialFeesApproval = row.FinancialFeesApproval,
                },
                NumberRegions = row.NumberRegions,
                CreationUser = row.CreationUser,
                EntityId = row.Inbox.EntityTypeId,
                FkLinkedAccountId = row.Inbox.FkLinkedAccountId,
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
            .Set<Internship>()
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

    public async Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context
            .InternshipModifications.Where(x => x.Id == id)
            .Select(x => x.RequestNumber)
            .FirstAsync(cancellationToken);
    }

    public async Task<InternshipModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .InternshipModifications.Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Region)
            .Include(x => x.Internship)
            .ThenInclude(x => x.Halls)
            .Include(x => x.InternshipModificationHalls)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public async Task<InternshipModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .InternshipModifications.AsNoTracking()
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.InternshipModificationHalls)
            .Include(x => x.Internship)
            .FirstAsync(x => x.RequestNumber == requestNumber);

    public async Task<InternshipModification> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.InternshipModifications.FirstAsync(x => x.RequestNumber == requestNumber);
}
