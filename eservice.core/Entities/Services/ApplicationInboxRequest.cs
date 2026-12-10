using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Accounts.Comapanies;
using core.Entities.Lookup;
using core.Entities.Master;
using core.Entities.Services;
using Core.Entities;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using Core.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.services;

[Table(nameof(ApplicationInboxRequest), Schema = nameof(Services))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class ApplicationInboxRequest : TransactionEntityBase
{
    [StringLength(50)]
    public string ApplicationNumber { get; set; }

    public long LicenceNumber { get; set; } = 0;

    public int? FkCompanyId { get; set; }

    // اسم الفعالية	نوع المناسبة	المدينة	المكان المستضيف	اسم الجهة المنظمة
    [StringLength(50)]
    public string? ParentRequestNumber { get; set; }

    [StringLength(50)]
    public string RequestNumber { get; set; }

    [StringLength(50)]
    public string ProcessInstanceId { get; set; }

    /// <summary>
    /// اسم المكان المستضيف بالانجليزية
    /// </summary>
    [StringLength(1000)]
    public string? HostPlaceEn { get; set; }

    /// <summary>
    /// اسم المكان المستضيف بالانجليزية
    /// </summary>
    [StringLength(1000)]
    public string? HostPlaceAr { get; set; }

    /// <summary>
    /// اسم الفعالية
    /// </summary>
    [StringLength(50)]
    public string? NameAr { get; set; }

    /// <summary>
    ///  اسم المدينة بالانجليزية
    /// </summary>
    [StringLength(50)]
    public string? NameEn { get; set; }

    /// <summary>
    /// اسم المدينة
    /// </summary>
    [StringLength(50)]
    public string? CityAr { get; set; }

    /// <summary>
    /// اسم المدينة بالانجليزية
    /// </summary>
    [StringLength(50)]
    public string? CityEn { get; set; }

    /// <summary>
    ///  اسم الجهة المنظمة باللغة العربية
    /// </summary>
    [StringLength(50)]
    public string? EntityAr { get; set; }

    /// <summary>
    /// اسم الجهة المنظمة باللغة الانجليزية
    /// </summary>
    [StringLength(50)]
    public string? EntityEn { get; set; }

    /// <summary>
    /// الاسم المختصر
    /// </summary>
    [StringLength(50)]
    public string? ShortName { get; set; }

    /// <summary>
    ///   نوع المناسبة بالعربية
    /// </summary>
    [StringLength(50)]
    public string ServiceNameAr { get; set; }

    /// <summary>
    /// نوع المناسبة بالانجليزية
    /// </summary>
    public string ServiceNameEn { get; set; }

    [StringLength(100)]
    public string StatusNameAr { get; set; }

    [StringLength(100)]
    public string StatusNameEn { get; set; }

    [StringLength(50)]
    public string ProcessNameAr { get; set; }

    [StringLength(50)]
    public string ProcessNameEn { get; set; }

    /// <summary>
    ///  تاريخ بداية الفعالية
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ نهاية الفاعلية
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string? IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }

    public TimeOnly? IssueAppointment { get; set; }

    public TimeOnly? DueAppointment { get; set; }
    public int? FkLinkedAccountId { get; set; }
    public string? EmployeeUserId { get; set; }

    /// <summary>
    /// المسؤول عن الطلب بالعربي
    /// </summary>
    public string? EmployeeNameAr { get; set; }

    /// <summary>
    /// مسؤول التراخيص بالانجليزية
    /// </summary>
    public string? EmployeeNameEn { get; set; }

    /// <summary>
    ///  مدير التراخيص بالعربية
    /// </summary>
    public string? ManagerLicenceNameAr { get; set; }

    /// <summary>
    ///  مدير التراخيص بالانجليزية
    /// </summary>
    public string? ManagerLicenceNameEn { get; set; }

    public string? ManagerLicenceUserId { get; set; }

    /// <summary>
    /// اسم المدير العام بالعربية
    /// </summary>
    public string? GeneralManagerNameAr { get; set; }

    /// <summary>
    ///  اسم المدير العام بالانجليزية
    /// </summary>
    public string? GeneralManagerNameEn { get; set; }

    public string? GeneralManagerUserId { get; set; }

    /// <summary>
    /// مدة معالجو الطلب
    /// </summary>
    public double TimeProcessing { get; set; }

    /// <summary>
    /// تاريخ بداية احتساب مدة الرجوع للخارجي، ويُعاد ضبطه عند تعديل مقدم الطلب وإعادة إرساله
    /// Start timestamp (UTC) for the external-return duration; falls back to <see cref="TransactionEntityBase.CreationDate"/> when null.
    /// Reset to now whenever the applicant edits and resubmits. Elapsed days are computed by the frontend.
    /// </summary>
    public DateTime? ExternalReturnTimerStartDate { get; set; }

    public int EntityTypeId { get; set; }

    public bool Visible { get; set; } = true;

    public string? LicenseDocId { get; set; }
    public string? LicenseDocIdEn { get; set; }

    /// <summary>
    /// process =>  canceld, new , modification
    /// </summary>
    public int ProcessId { get; set; }

    public int FKServiceId { get; set; }

    public int FKStatusId { get; set; }

    public string? FkCurrentAssigneeUserId { get; set; }
    public bool IsLocalEvent { get; set; } = false;

    public DateTime? LicenseIssueDate { get; set; }

    [ForeignKey(nameof(FKServiceId))]
    public Service Service { get; set; }

    [ForeignKey(nameof(FKStatusId))]
    public Status Status { get; set; }

    [ForeignKey(nameof(ProcessId))]
    public EnumValue Process { get; set; }

    [ForeignKey(nameof(FkCompanyId))]
    public Company Company { get; set; }

    public int? FkCityId { get; set; }

    [ForeignKey(nameof(FkCityId))]
    public SubLookup City { get; set; }

    public int? FkRegionId { get; set; }

    [ForeignKey(nameof(FkRegionId))]
    public LookUp Region { get; set; }

    public int? FkLocationId { get; set; }

    public int? FkLocationCategoryId { get; set; }

    [ForeignKey(nameof(FkLocationId))]
    public CapabilitiesHeadquarter HostPlace { get; set; }

    [ForeignKey(nameof(FkLocationCategoryId))]
    public EnumValue? LocationCategory { get; set; }

    [ForeignKey(nameof(FkCurrentAssigneeUserId))]
    public ApplicationUser? CurrentAssigneeUser { get; set; }
    public ICollection<ServicesCalender> ServicesCalenders { get; set; }
        = new List<ServicesCalender>();
    public void MergePlaceChanges(SubLookup city, CapabilitiesHeadquarter? hostPlace, LookUp region)
    {
        // The city id matters, not just the names: the portal event and the inbox listings read the City navigation.
        FkCityId = city.Id;
        CityAr = city.SubLookupAr;
        CityEn = city.SubLookupEn;
        HostPlaceAr = hostPlace?.NameAr;
        HostPlaceEn = hostPlace?.NameEn;
        FkRegionId = region.Id;
    }

    public void MergeDateChanges(
        DateTime? issueDateGregorian,
        DateTime? dueDateGregorian,
        TimeOnly issueAppointment,
        TimeOnly dueAppointment,
        string? issueDateHijri,
        string? dueDateHijri
    )
    {
        IssueDateGregorian = issueDateGregorian;
        DueDateGregorian = dueDateGregorian;
        IssueAppointment = issueAppointment;
        IssueAppointment = issueAppointment;
        DueAppointment = dueAppointment;
        DueDateHijri = dueDateHijri;
        IssueDateHijri = issueDateHijri;
    }

    public void MergeNameChanges(string nameAr, string nameEn, string shortName)
    {
        NameAr = nameAr;
        NameEn = nameEn;
        ShortName = shortName;
    }
}
