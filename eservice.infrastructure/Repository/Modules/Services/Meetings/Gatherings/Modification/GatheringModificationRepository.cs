using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.Services.Meetings.Gatherings.Modification.ReadModels;
using core.Models.Services.Meetings.Modification.ReadModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using core.Models.SharedModels;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.Meetings.Gatherings.Modification;

public sealed class GatheringModificationRepository
    : GenericRepository<GatheringModification>,
        IGatheringModificationRepository
{
    private readonly IUserContext _userContext;
    public GatheringModificationRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        _userContext = userContext;
    }

    public async Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context
            .GatheringModifications.Where(x => x.Id == id)
            .Select(x => x.RequestNumber)
            .FirstAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves gathering venue and modification-related information
    /// for updating employee modification details.
    /// </summary>
    /// <param name="id">Gathering ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see cref="UpdateEmployeeModification"/> object if found; otherwise null.</returns>
    public async Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<Gathering>()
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

    public async Task<GatheringModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .GatheringModifications.Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Region)
            .Include(x => x.GatheringModificationHalls)
            .Include(x => x.Gathering)
            .ThenInclude(x => x.Halls)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public async Task<GatheringModificationSummaryReadModel?> GetGatheringModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default)
    {
        var row = await context
            .GatheringModifications
            .AsNoTracking()
            .AsSingleQuery()
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Gathering)
            .Select(mod => new
            {
                Id = mod.Id,
                RequestNumber = mod.RequestNumber,
                CreationDate = mod.CreationDate,

                NameAr = mod.NameAr,
                NameEn = mod.NameEn,
                ShortName = mod.ShortName,
                EditReason = mod.EditReason,
                NumberRegions = mod.NumberRegions,

                IssueAppointment = mod.IssueAppointment,
                DueAppointment = mod.DueAppointment,

                IssueDateGregorian = mod.IssueDateGregorian,
                DueDateGregorian = mod.DueDateGregorian,
                IssueDateHijri = mod.IssueDateHijri,
                DueDateHijri = mod.DueDateHijri,

                AmountOfRentedArea = mod.AmountOfRentedArea,
                IsDateChanged = mod.IsDateChanged,
                IsPlaceChanged = mod.IsPlaceChanged,

                BaseRequestNumber = mod.Gathering.RequestNumber,
                BaseLicenceNumber = (long?)mod.Gathering.LicenceNumber,
                BaseCreationDate = (DateTime?)mod.Gathering.CreationDate,

                ApplicantNameAr = mod.Gathering.LinkedAccount != null
                    ? mod.Gathering.LinkedAccount.NameAr
                    : null,

                ApplicantNameEn = mod.Gathering.LinkedAccount != null
                    ? mod.Gathering.LinkedAccount.Name
                    : null,

                OwnerName = mod.Gathering.OwnerName,
                LocalAttendeesNumber = (int?)mod.Gathering.LocalAttendeesNumber,
                InternationalAttendeesNumber = (int?)mod.Gathering.InternationalAttendeesNumber,

                BaseIssueDateGregorian = mod.Gathering.IssueDateGregorian,
                BaseDueDateGregorian = mod.Gathering.DueDateGregorian,
                BaseIssueDateHijri = mod.Gathering.IssueDateHijri,
                BaseDueDateHijri = mod.Gathering.DueDateHijri,

                BaseCityNameAr = mod.Gathering.City != null ? mod.Gathering.City.SubLookupAr : null,
                BaseCityNameEn = mod.Gathering.City != null ? mod.Gathering.City.SubLookupEn : null,

                BaseLocationId = mod.Gathering.Location != null ? (int?)mod.Gathering.Location.Id : null,
                BaseLocationNameAr = mod.Gathering.Location != null ? mod.Gathering.Location.NameAr : null,
                BaseLocationNameEn = mod.Gathering.Location != null ? mod.Gathering.Location.NameEn : null,

                BaseServiceNameAr = mod.Gathering.Service != null ? mod.Gathering.Service.NameAr : null,
                BaseServiceNameEn = mod.Gathering.Service != null ? mod.Gathering.Service.Name : null,

                BaseNameAr = mod.Gathering.NameAr,
                BaseNameEn = mod.Gathering.NameEn,

                EntityTypeNameAr =
                    mod.Gathering.LinkedAccount != null &&
                    mod.Gathering.LinkedAccount.EntityType != null
                        ? mod.Gathering.LinkedAccount.EntityType.NameAr
                        : null,

                EntityTypeNameEn =
                    mod.Gathering.LinkedAccount != null &&
                    mod.Gathering.LinkedAccount.EntityType != null
                        ? mod.Gathering.LinkedAccount.EntityType.Name
                        : null,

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

                Inbox = context.ApplicationInboxRequests
                    .AsNoTracking()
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
                        InboxEntity = x
                    })
                    .FirstOrDefault(),

                BaseInbox = context.ApplicationInboxRequests
                    .AsNoTracking()
                    .Where(x => x.RequestNumber == mod.Gathering.RequestNumber)
                    .Select(x => new
                    {
                        x.ApplicationNumber,
                        x.StatusNameAr,
                        x.StatusNameEn,
                        x.FKStatusId
                    })
                    .FirstOrDefault(),

                LatestInvoice = context.Invoices
                    .AsNoTracking()
                    .Where(i => i.FKRequestId == mod.RequestNumber)
                    .OrderByDescending(i => i.CreationDate)
                    .Select(i => new InvoiceModel
                    {
                        Id = i.Id,
                        FKRequestId = i.FKRequestId,
                        InvoiceNumber = i.InvoiceNumber,
                        IsPaid = i.IsPaid,
                        Amount = i.Amount,
                        AmountDue = i.AmountDue ?? 0,
                        PaymentDate = i.PaymentDate,
                        DueDate = i.DueDate ?? DateTime.MinValue,
                        ExpiryDate = i.ExpiryDate ?? DateTime.MinValue,
                        FkBankId = i.FkBankId,
                        Note = i.Note,
                        InvoiceAccount = i.InvoiceAccount
                    })
                    .FirstOrDefault(),

                Halls = mod.GatheringModificationHalls
                    .Select(h => new MeetingRequestHallSummaryReadModel
                    {
                        HallNameAr = h.Hall != null ? h.Hall.NameAr : null,
                        HallName = h.Hall != null ? h.Hall.NameEn : null,
                        Capacity = h.Hall != null ? h.Hall.Capacity : 0
                    })
                    .ToList(),

                NumberHalls = mod.GatheringModificationHalls.Count(),

                TotalArea =
                    mod.GatheringModificationHalls
                        .Select(h =>
                            h.Hall != null && h.Hall.CapabilitiesHeadquarter != null
                                ? (double?)h.Hall.CapabilitiesHeadquarter.TotalArea
                                : null)
                        .FirstOrDefault() ?? 0d,

                DurationDays =
                    mod.IssueDateGregorian != null &&
                    mod.DueDateGregorian != null
                        ? EF.Functions.DateDiffDay(
                            mod.IssueDateGregorian,
                            mod.DueDateGregorian)
                        : (int?)null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row == null)
            return null;

        var invoiceList = row.LatestInvoice == null
            ? new List<InvoiceModel>()
            : new List<InvoiceModel> { row.LatestInvoice };

        var roleNames =
            _userContext.RoleIds.Exist
                ? _userContext.RoleIds.Value.ToList()
                : new List<string>();

        var isInternalUser =
            RoleNames.RoleRank
                .Select(x => x.Key)
                .Intersect(roleNames)
                .Any();

        int? modFkStatusId = row.Inbox?.FKStatusId;
        string? modStatusNameAr = row.Inbox?.StatusNameAr;
        string? modStatusNameEn = row.Inbox?.StatusNameEn;

        if (row.Inbox != null && modFkStatusId.HasValue)
        {
            var inboxStatus = (ApplicationRequestStatus)modFkStatusId.Value;

            var forceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision ||
                inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision ||
                inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision ||
                inboxStatus == ApplicationRequestStatus.PendingRequestSelection ||
                inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager ||
                inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense ||
                inboxStatus == ApplicationRequestStatus.ReturnedAfterModification ||
                inboxStatus == ApplicationRequestStatus.ReturnedForModification;

            if (!isInternalUser && forceUnderProcessing)
            {
                modFkStatusId = (int)ApplicationRequestStatus.UnderProcessing;
                modStatusNameAr = "قيد الدراسة";
                modStatusNameEn = "Under Processing";
            }
        }

        var modification = new MeetingModificationReadModel
        {
            Id = row.Id,
            RequestNumber = row.RequestNumber,
            ApplicationNumber = row.Inbox?.ApplicationNumber ?? string.Empty,
            NumberRegions = row.NumberRegions ?? 0,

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
                LookupEn = row.LocationCategoryEn
            },

            Region = new LookupModel
            {
                LookupAr = row.RegionAr,
                LookupEn = row.RegionEn
            },

            City = new SubLookupModel
            {
                SubLookupAr = row.CityAr,
                SubLookupEn = row.CityEn
            },

            LocationId = row.LocationId,

            Location = new CapabilitiesHeadquarter
            {
                Id = row.LocationId ?? 0,
                NameAr = row.LocationNameAr,
                NameEn = row.LocationNameEn
            },

            EmployeeNameAr = row.Inbox?.EmployeeNameAr,
            EmployeeName = row.Inbox?.EmployeeNameEn,

            StatusNameAr = modStatusNameAr,
            StatusName = modStatusNameEn,
            StatusId = modFkStatusId,

            ServiceNameAr = row.Inbox?.ServiceNameAr,
            ServiceName = row.Inbox?.ServiceNameEn,

            BaseStatusNameAr = row.BaseInbox?.StatusNameAr,
            BaseStatusName = row.BaseInbox?.StatusNameEn,
            BaseStatusId = row.BaseInbox?.FKStatusId,

            NumberHalls = row.NumberHalls,
            TotalArea = row.TotalArea,
            Halls = row.Halls,

            ApplicationInbox = row.Inbox?.InboxEntity,
            Invoice = invoiceList,

            IsDateChanged = row.IsDateChanged,
            IsPlaceChanged = row.IsPlaceChanged,

            InformationCorrectApproval = row.InformationCorrectApproval,
            FinancialFeesApproval = row.FinancialFeesApproval,
            ConditionsAndTermsApproval = row.ConditionsAndTermsApproval
        };

        // preserve all original properties, override only these three
        if (modification.ApplicationInbox != null)
        {
            modification.ApplicationInbox.StatusNameAr = modStatusNameAr;
            modification.ApplicationInbox.StatusNameEn = modStatusNameEn;
            modification.ApplicationInbox.FKStatusId = (int)modFkStatusId;
        }

        return new GatheringModificationSummaryReadModel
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

                NameAr = row.BaseNameAr ?? string.Empty,
                NameEn = row.BaseNameEn ?? string.Empty,

                Invoice = invoiceList
            },

            Modification = modification
        };
    }

    public async Task<GatheringModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .GatheringModifications.AsNoTracking()
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.GatheringModificationHalls)
            .Include(x => x.Gathering)
            .FirstAsync(x => x.RequestNumber == requestNumber);

    public async Task<GatheringModification> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.GatheringModifications.FirstAsync(x => x.RequestNumber == requestNumber);
}
