using System.ComponentModel.DataAnnotations;
using core.Models.Auth;

namespace core.Models.services;

public class ApplicantInboxRequestModel : IModelMarker
{
    public int Id { get; set; }

    // اسم الفعالية	نوع المناسبة	المدينة	المكان المستضيف	اسم الجهة المنظمة
    [StringLength(50)]
    public string RequestNumber { get; set; }

    /// <summary>
    /// اسم المكان المستضيف بالانجليزية
    /// </summary>
    [StringLength(50)]
    public string? HostPlaceEn { get; set; }

    /// <summary>
    /// اسم المكان المستضيف بالانجليزية
    /// </summary>
    [StringLength(50)]
    public string? HostPlaceAr { get; set; }

    public string? LocationNameAr { get; set; }
    public string? LocationNameEn { get; set; }

    /// <summary>
    /// اسم الفعالية
    /// </summary>
    [StringLength(50)]
    public string? NameAr { get; set; }

    /// <summary>
    ///  اسم الفعالية بالانجليزية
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
    public string ServiceName { get; set; }
    public string ServiceNameAr { get; set; }

    /// <summary>
    /// نوع المناسبة بالانجليزية
    /// </summary>
    public string ServiceNameEn { get; set; }

    /// <summary>
    ///  تاريخ بداية الفعالية
    /// </summary>
    public DateTime? IssueDate { get; set; }

    /// <summary>
    ///  تاريخ نهاية الفاعلية
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// المسؤول عن الطلب
    /// </summary>
    public string? RequestAssigneeName { get; set; }

    /// <summary>
    /// المسؤول عن الطلب
    /// </summary>
    public string? RequestAssigneeNameAr { get; set; }

    /// <summary>
    /// اسم المدير
    /// </summary>
    public string? ManagerName { get; set; }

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

    /// <summary>
    /// اسم المدير العام بالعربية
    /// </summary>
    public string? GeneralManagerNameAr { get; set; }

    /// <summary>
    ///  اسم المدير العام بالانجليزية
    /// </summary>
    public string? GeneralManagerNameEn { get; set; }

    /// <summary>
    /// مدة معالجو الطلب
    /// </summary>
    public double? TimeProcessing { get; set; }

    /// <summary>
    /// تاريخ بداية احتساب مدة الرجوع للخارجي، ويُعاد ضبطه عند تعديل مقدم الطلب وإعادة إرساله
    /// Start timestamp (UTC) for the external-return duration; null means measure from CreationDate.
    /// </summary>
    public DateTime? ExternalReturnTimerStartDate { get; set; }

    public int FKServiceId { get; set; }
    public int FKStatusId { get; set; }
    public string ApplicationNumber { get; set; }

    public string StatusNameAr { get; set; }
    public string StatusNameEn { get; set; }
    public string ProcessNameAr { get; set; }
    public string ProcessNameEn { get; set; }
    public int ProcessId { get; set; }

    public DateTime? CreationDate { get; set; }

    public bool? Visible { get; set; }

    public string? ApplicantNameAr { get; set; }
    public string? ApplicantNameEn { get; set; }

    /// <summary>
    /// البريد الالكتروني لمقدم الطلب
    /// </summary>
    public string? ApplicantEmail { get; set; }

    /// <summary>
    /// رقم جوال مقدم الطلب
    /// </summary>
    public string? ApplicantPhone { get; set; }

    /// <summary>
    /// رقم ترخيص الخاص بالطلب
    /// </summary>
    public long? LicenseNumber { get; set; }

    /// <summary>
    /// الرقم الموحد للجهة المرتبطة بالطلب
    /// </summary>
    public string? EntityUnionNumber { get; set; }

    public string? EmployeeUserId { get; set; }
    public string? ManagerLicenceUserId { get; set; }
    public string? GeneralManagerUserId { get; set; }
    public string? ParentRequestNumber { get; set; }
    public string? FkCurrentAssigneeUserId { get; set; }
    public string? LicenseDocId { get; set; }
    public string? LicenseDocIdEn { get; set; }

    public UserModel CurrentAssigneeUser { get; set; }

    public DateTime? LastUpdateDate { get; set; }
    public string? CivilDefenseDocId { get; set; }
    public int? FkLinkedAccountId { get; set; }
    public int EntityTypeId { get; set; }

    public DateTime? IssueDateGregorian { get; set; }
    public DateTime? DueDateGregorian { get; set; }

    public string CityNameAr { get; set; }
    public string CityNameEn { get; set; }
    public string RegionNameAr { get; set; }
    public string RegionNameEn { get; set; }
}
