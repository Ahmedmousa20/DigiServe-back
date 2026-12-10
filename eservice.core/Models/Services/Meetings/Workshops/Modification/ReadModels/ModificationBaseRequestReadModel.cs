using Core.Entities.Auth;
using core.Models.Payments;

namespace core.Models.Services.Meetings.Workshops.Modification.ReadModels;

public sealed class ModificationBaseRequestReadModel
{
    // Applicant
    public string ApplicantNameAr { get; set; } = default!;
    public string ApplicantName { get; set; } = default!;
    public string ApplicantSSN { get; set; } = default!;
    public DateTime ApplicantBirthDate { get; set; }

    public string ApplicantNationalityAr { get; set; } = default!;
    public string ApplicantNationality { get; set; } = default!;
    public string ApplicantPhoneNumber { get; set; } = default!;
    public string ApplicantEmail { get; set; } = default!;

    public string ApplicantEducationLevelAr { get; set; } = default!;
    public string ApplicantEducationLevel { get; set; } = default!;
    public string ApplicantGenderAr { get; set; } = default!;
    public string ApplicantGender { get; set; } = default!;

    // Base request info
    public string ApplicationNumber { get; set; } = default!;
    public string RequestNumber { get; set; } = default!;
    public double? NumberRegions { get; set; } = default!;
    public long LicenceNumber { get; set; }

    // Original workshop status (from inboxWorkshop)
    public string? MeetingRequestStatusNameAr { get; set; }
    public string? MeetingRequestStatusName { get; set; }
    public int? FkStatusId { get; set; }

    // Original workshop dates
    public DateTime CreationDate { get; set; }

    // Location / city (ORIGINAL workshop)
    public string CityNameAr { get; set; } = default!;
    public string CityName { get; set; } = default!;
    /// <summary>معرف المقر - يُستخدم لفتح تفاصيل الموقع</summary>
    public int? LocationId { get; set; }

    public string LocationNameAr { get; set; } = default!;
    public string LocationName { get; set; } = default!;
    public string RegionAr { get; set; } = default!;
    public string Region { get; set; } = default!;

    // Service (نوع الترخيص المقدم)
    public string ServiceNameAr { get; set; } = default!;
    public string ServiceName { get; set; } = default!;

    // Entity type
    public string EntityTypeNameAr { get; set; } = default!;
    public string EntityTypeName { get; set; } = default!;

    // Owner & counts
    public string OwnerName { get; set; } = default!;
    public int LocalAttendeesNumber { get; set; }
    public int InternationalAttendeesNumber { get; set; }
    public int TotalAttendees => LocalAttendeesNumber + InternationalAttendeesNumber;

    // Financial
    public ICollection<InvoiceModel> Invoice { get; set; } = new List<InvoiceModel>();
    public DateTime IssueDateGregorian { get; set; }
    public DateTime DueDateGregorian { get; set; }
    public string IssueDateHijri { get; set; }
    public string DueDateHijri { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public UserProfile CreationUser { get; set; }
}
