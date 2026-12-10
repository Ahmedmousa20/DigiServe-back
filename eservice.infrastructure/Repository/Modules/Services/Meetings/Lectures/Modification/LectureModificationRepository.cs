using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Entities.Services.Meetings.Lecture.New;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using core.Models.SharedModels;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.Meetings.Lectures.Modification;

public sealed class LectureModificationRepository
    : GenericRepository<LectureModification>,
        ILectureModificationRepository
{
    private readonly IUserContext _userContext;

    public LectureModificationRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        _userContext = userContext;
    }

    public async Task<LectureModificationSummaryReadModel?> GetLectureModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var invoices = context.Invoices.AsNoTracking()
            .OrderByDescending(i => i.CreationDate)
            .ThenByDescending(i => i.Id)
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
            });

        var row = await context
            .LectureModifications.AsNoTracking()
            .AsSingleQuery()
            .Where(mod => mod.RequestNumber == requestNumber)
            .Select(mod => new
            {
                ModId = mod.Id,
                ModRequestNumber = mod.RequestNumber,
                ModCreationDate = mod.CreationDate,
                ModNameAr = mod.NameAr,
                ModNameEn = mod.NameEn,
                ModShortName = mod.ShortName,
                ModEditReason = mod.EditReason,
                ModIssueAppointment = mod.IssueAppointment,
                ModDueAppointment = mod.DueAppointment,
                ModIssueDateGregorian = mod.IssueDateGregorian,
                ModIssueDateHijri = mod.IssueDateHijri,

                mod.FKRegionId,
                mod.FKCityId,
                mod.FKLocationCategoryId,
                mod.FKLocationId,
                mod.NumberRegions,
                mod.AmountOfRentedArea,

                // Applicant / Lecture info
                MainRequestNumber = mod.Lecture.RequestNumber,
                LectureLicenceNumber = (long?)mod.Lecture.LicenceNumber,
                LectureCreationDate = (DateTime?)mod.Lecture.CreationDate,
                LectureIssueDateGregorian = mod.Lecture.IssueDateGregorian,
                LectureIssueDateHijri = mod.Lecture.IssueDateHijri,

                ApplicantNameAr = mod.Lecture.LinkedAccount != null ? mod.Lecture.LinkedAccount.NameAr : null,
                ApplicantNameEn = mod.Lecture.LinkedAccount != null ? mod.Lecture.LinkedAccount.Name : null,

                OwnerName = mod.Lecture.OwnerName,
                LocalAttendeesNumber = (int?)mod.Lecture.LocalAttendeesNumber,
                InternationalAttendeesNumber = (int?)mod.Lecture.InternationalAttendeesNumber,

                LectureRegionAr = mod.Lecture.Region != null ? mod.Lecture.Region.LookupAr : null,
                LectureRegionEn = mod.Lecture.Region != null ? mod.Lecture.Region.LookupEn : null,
                LectureCityNameAr = mod.Lecture.City != null ? mod.Lecture.City.SubLookupAr : null,
                LectureCityNameEn = mod.Lecture.City != null ? mod.Lecture.City.SubLookupEn : null,
                LectureLocationId = mod.Lecture.Location != null ? (int?)mod.Lecture.Location.Id : null,
                LectureLocationNameAr = mod.Lecture.Location != null ? mod.Lecture.Location.NameAr : null,
                LectureLocationNameEn = mod.Lecture.Location != null ? mod.Lecture.Location.NameEn : null,
                LectureServiceNameAr = mod.Lecture.Service != null ? mod.Lecture.Service.NameAr : null,
                LectureServiceNameEn = mod.Lecture.Service != null ? mod.Lecture.Service.Name : null,

                EntityTypeNameAr = mod.Lecture.LinkedAccount != null && mod.Lecture.LinkedAccount.EntityType != null
                    ? mod.Lecture.LinkedAccount.EntityType.NameAr
                    : null,
                EntityTypeNameEn = mod.Lecture.LinkedAccount != null && mod.Lecture.LinkedAccount.EntityType != null
                    ? mod.Lecture.LinkedAccount.EntityType.Name
                    : null,

                BaseNameAr = mod.Lecture.NameAr,
                BaseNameEn = mod.Lecture.NameEn,
                // Lookups shown in UI (modification)
                ModLocationCategoryAr = mod.LocationCategory != null ? mod.LocationCategory.NameAr : null,
                ModLocationCategoryEn = mod.LocationCategory != null ? mod.LocationCategory.Name : null,
                ModRegionAr = mod.Region != null ? mod.Region.LookupAr : null,
                ModRegionEn = mod.Region != null ? mod.Region.LookupEn : null,
                ModCityAr = mod.City != null ? mod.City.SubLookupAr : null,
                ModCityEn = mod.City != null ? mod.City.SubLookupEn : null,
                ModLocationId = mod.Location != null ? (int?)mod.Location.Id : null,
                ModLocationNameAr = mod.Location != null ? mod.Location.NameAr : null,
                ModLocationNameEn = mod.Location != null ? mod.Location.NameEn : null,

                IsDateChanged = mod.IsDateChanged,
                IsPlaceChanged = mod.IsPlaceChanged,
                ConditionsAndTermsApproval = mod.ConditionsAndTermsApproval,
                InformationCorrectApproval = mod.InformationCorrectApproval,
                FinancialFeesApproval = mod.FinancialFeesApproval,
                // ===== Status + Application numbers =====
                InboxMod = context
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

                // Inbox for the ORIGINAL Lecture request (by Lecture.RequestNumber)
                InboxLecture = context
                    .ApplicationInboxRequests.AsNoTracking()
                    .Where(x => x.RequestNumber == mod.Lecture.RequestNumber)
                    .Select(x => new
                    {
                        x.ApplicationNumber,
                        x.StatusNameAr,
                        x.StatusNameEn,
                        x.FKStatusId,
                        x.LicenceNumber,
                    })
                    .FirstOrDefault(),

                LectureInvoice = invoices.FirstOrDefault(i => i.FKRequestId == mod.Lecture.RequestNumber),
                ModificationInvoice = invoices.FirstOrDefault(i => i.FKRequestId == mod.RequestNumber),

                Halls = mod
                    .LectureModificationHalls.Select(h => new LectureHallSummaryReadModel
                    {
                        HallNameAr = h.Hall != null ? h.Hall.NameAr : null,
                        HallName = h.Hall != null ? h.Hall.NameEn : null,
                        Capacity = h.Hall != null ? h.Hall.Capacity : 0,
                    })
                    .ToList(),

                NumberHalls = mod.LectureModificationHalls.Count(),

                TotalArea = mod.LectureModificationHalls.Select(h =>
                        h.Hall != null && h.Hall.CapabilitiesHeadquarter != null
                            ? (double?)h.Hall.CapabilitiesHeadquarter.TotalArea
                            : null
                    )
                    .FirstOrDefault()
                ?? 0d,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row == null)
            return null;

        // معالجة الـ Status (بدون تعديل الـ anonymous type)
        var roleNames = _userContext.RoleIds.Exist ? _userContext.RoleIds.Value.ToList() : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        // قيم افتراضية جاية من الـ InboxMod لو موجود
        int? modFkStatusId = row.InboxMod?.FKStatusId;
        string? modStatusNameAr = row.InboxMod?.StatusNameAr;
        string? modStatusNameEn = row.InboxMod?.StatusNameEn;

        var shouldForceUnderProcessing = false;

        // بدل applicationInbox != null استخدم InboxMod != null
        if (row.InboxMod != null && modFkStatusId.HasValue)
        {
            var inboxStatus = (ApplicationRequestStatus)modFkStatusId.Value;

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

        // لو External user و status من الحالات دي → اعرضه UnderProcessing في الـ UI
        if (row.InboxMod != null && !isInternalUser && shouldForceUnderProcessing)
        {
            modFkStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            modStatusNameAr = "قيد الدراسة";
            modStatusNameEn = "Under Processing";
        }

        if (row.InboxMod?.InboxEntity != null && modFkStatusId.HasValue)
        {
            row.InboxMod.InboxEntity.StatusNameAr = modStatusNameAr;
            row.InboxMod.InboxEntity.StatusNameEn = modStatusNameEn;
            row.InboxMod.InboxEntity.FKStatusId = modFkStatusId.Value;
        }

        var licenceNumber = row.InboxLecture?.LicenceNumber is > 0
            ? row.InboxLecture.LicenceNumber
            : row.LectureLicenceNumber ?? 0;

        return new LectureModificationSummaryReadModel
        {
            Id = (int)row.ModId,
            RequestNumber = row.MainRequestNumber ?? string.Empty,
            LicenceNumber = licenceNumber,

            BaseRequest = new ModificationBaseRequestReadModel
            {
                RequestNumber = row.MainRequestNumber ?? string.Empty,
                ApplicationNumber = row.InboxLecture?.ApplicationNumber ?? string.Empty,
                LicenceNumber = licenceNumber,

                ApplicantNameAr = row.ApplicantNameAr ?? string.Empty,
                ApplicantName = row.ApplicantNameEn ?? string.Empty,

                LectureStatusNameAr = row.InboxLecture?.StatusNameAr,
                LectureStatusName = row.InboxLecture?.StatusNameEn,
                FkStatusId = row.InboxLecture?.FKStatusId,

                CreationDate = row.LectureCreationDate ?? DateTime.MinValue,

                RegionAr = row.LectureRegionAr ?? string.Empty,
                Region = row.LectureRegionEn ?? string.Empty,
                CityNameAr = row.LectureCityNameAr ?? string.Empty,
                CityName = row.LectureCityNameEn ?? string.Empty,
                LocationId = row.LectureLocationId,
                LocationNameAr = row.LectureLocationNameAr ?? string.Empty,
                LocationName = row.LectureLocationNameEn ?? string.Empty,

                ServiceNameAr = row.LectureServiceNameAr ?? string.Empty,
                ServiceName = row.LectureServiceNameEn ?? string.Empty,

                EntityTypeNameAr = row.EntityTypeNameAr ?? string.Empty,
                EntityTypeName = row.EntityTypeNameEn ?? string.Empty,

                OwnerName = row.OwnerName ?? string.Empty,
                LocalAttendeesNumber = row.LocalAttendeesNumber ?? 0,
                InternationalAttendeesNumber = row.InternationalAttendeesNumber ?? 0,
                NameAr = row.BaseNameAr ?? string.Empty,
                NameEn = row.BaseNameEn ?? string.Empty,
                IssueDateGregorian = row.LectureIssueDateGregorian,
                DueDateGregorian = row.LectureIssueDateGregorian,
                IssueDateHijri = row.LectureIssueDateHijri ?? string.Empty,
                DueDateHijri = row.LectureIssueDateHijri ?? string.Empty,

                Invoice = row.LectureInvoice is null ? [] : [row.LectureInvoice],
            },

            Modification = new LectureModificationReadModel
            {
                Id = row.ModId,
                RequestNumber = row.ModRequestNumber,
                ApplicationNumber = row.InboxMod?.ApplicationNumber ?? string.Empty,

                NameAr = row.ModNameAr ?? string.Empty,
                NameEn = row.ModNameEn ?? string.Empty,
                ShortName = row.ModShortName ?? string.Empty,
                EditReason = row.ModEditReason ?? string.Empty,

                IssueAppointment = row.ModIssueAppointment,
                DueAppointment = row.ModDueAppointment,
                ModCreationDate = row.ModCreationDate,
                CreationDate = row.ModCreationDate,

                LectureDate = row.ModIssueDateGregorian,

                IssueDateGregorian = row.ModIssueDateGregorian,
                DueDateGregorian = row.ModIssueDateGregorian,
                IssueDateHijri = row.ModIssueDateHijri ?? string.Empty,
                DueDateHijri = row.ModIssueDateHijri ?? string.Empty,

                FKLocationCategoryId = row.FKLocationCategoryId,
                FKRegionId = row.FKRegionId,
                FKCityId = row.FKCityId,
                FKLocationId = row.FKLocationId,
                NumberRegions = row.NumberRegions,
                AmountOfRentedArea = row.AmountOfRentedArea,

                LocationCategory = new LookupModel
                {
                    LookupAr = row.ModLocationCategoryAr,
                    LookupEn = row.ModLocationCategoryEn,
                },
                Region = new LookupModel { LookupAr = row.ModRegionAr, LookupEn = row.ModRegionEn },
                City = new SubLookupModel { SubLookupAr = row.ModCityAr, SubLookupEn = row.ModCityEn },
                LocationId = row.ModLocationId,
                Location = new CapabilitiesHeadquarter
                {
                    Id = row.ModLocationId ?? 0,
                    NameAr = row.ModLocationNameAr,
                    NameEn = row.ModLocationNameEn,
                },

                EmployeeNameAr = row.InboxMod?.EmployeeNameAr,
                EmployeeName = row.InboxMod?.EmployeeNameEn,
                ModificationStatusNameAr = modStatusNameAr,
                ModificationStatusName = modStatusNameEn,
                FkStatusId = modFkStatusId,

                ModServiceNameAr = row.InboxMod?.ServiceNameAr,
                ModServiceName = row.InboxMod?.ServiceNameEn,

                LectureStatusNameAr = row.InboxLecture?.StatusNameAr,
                LectureStatusName = row.InboxLecture?.StatusNameEn,
                LectureRegionAr = row.LectureRegionAr,
                LectureRegion = row.LectureRegionEn,
                LectureCityNameAr = row.LectureCityNameAr,
                LectureCityName = row.LectureCityNameEn,
                LectureLocationNameAr = row.LectureLocationNameAr,
                LectureLocationName = row.LectureLocationNameEn,

                ModRegionAr = row.ModRegionAr,
                ModRegion = row.ModRegionEn,
                ModCityNameAr = row.ModCityAr,
                ModCityName = row.ModCityEn,
                ModLocationNameAr = row.ModLocationNameAr,
                ModLocationName = row.ModLocationNameEn,

                NumberHalls = row.NumberHalls,
                TotalArea = row.TotalArea,
                Halls = row.Halls,

                ApplicationInbox = row.InboxMod?.InboxEntity,

                Invoice = row.ModificationInvoice is null ? [] : [row.ModificationInvoice],
                IsDateChanged = row.IsDateChanged,
                IsPlaceChanged = row.IsPlaceChanged,
                InformationCorrectApproval = row.InformationCorrectApproval,
                FinancialFeesApproval = row.FinancialFeesApproval,
                ConditionsAndTermsApproval = row.ConditionsAndTermsApproval,
            },
        };
    }

    /// <summary>
    /// Retrieves Lecture venue and modification-related information
    /// for updating employee modification details.
    /// </summary>
    /// <param name="id">Lecture ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see cref="UpdateEmployeeModification"/> object if found; otherwise null.</returns>
    public async Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<Lecture>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new UpdateEmployeeModification
            {
                // --- Dates (Gregorian/Hijri) ---
                //IssueDateGregorian = x.IssueDateGregorian,
                //DueDateGregorian = x.DueDateGregorian,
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
            .LectureModifications.Where(x => x.Id == id)
            .Select(x => x.RequestNumber)
            .FirstAsync(cancellationToken);
    }

    public async Task<LectureModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .LectureModifications.Include(x => x.LectureModificationHalls)
            .Include(x => x.Lecture)
            .ThenInclude(x => x.Halls)
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Region)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public async Task<LectureModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .LectureModifications.AsNoTracking()
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.LectureModificationHalls)
            .Include(x => x.Lecture)
            .FirstAsync(x => x.RequestNumber == requestNumber);

    public async Task<LectureModification> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.LectureModifications.FirstAsync(x => x.RequestNumber == requestNumber);
}
