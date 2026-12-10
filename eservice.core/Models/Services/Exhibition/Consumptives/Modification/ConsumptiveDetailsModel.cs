using System.ComponentModel.DataAnnotations;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.EconomicClassification;
using Core.Models.Login;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.New;
using core.Models.services.Exhibition.Informatives;
using core.Models.Services.RequestActionLogs;
using Core.Models.Setting;

namespace core.Models.Services.Exhibition.Consumptives.Modification;

public class ConsumptiveDetailsModel
{
    /// <summary>
    /// هل قدّم الطلب طلب إظهار الفعالية على تقويم البوابة الإلكترونية
    /// </summary>
    public bool HasCalenderRequest { get; set; }

    /// <summary>
    /// مستندات روزنامة البوابة الإلكترونية المسجلة على الطلب (بوستر / صور / فيديو)
    /// </summary>
    public List<ServicesCalenderDocModel>? CalenderDocs { get; set; }

    public int Id { get; set; }

    public InvoiceModel? Invoice { get; set; }
    public List<RelatedRequestsModel>? RelatedRequests { get; set; }

    // Summary section

    public string RequestNumber { get; set; }
    public string DescriptionAr { get; set; }
    public string Goals { get; set; }

    public string Description { get; set; }
    public DateTime CreationDate { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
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

    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string LicenseTypeAr { get; set; }
    public string LicenseTypeEn { get; set; }

    public string? CityNameAr { get; set; }
    public string? CityNameEn { get; set; }
    public string? ShortName { get; set; }

    /// <summary>
    ///  الرؤيه
    /// </summary>
    [StringLength(4000)]
    public string Vision { get; set; }

    /// <summary>
    ///  الرساله
    /// </summary>
    [StringLength(4000)]
    public string Message { get; set; }

    /// <summary>
    ///  الموقع الالكتروني
    /// </summary>
    /// </summary>
    public string? Website { get; set; }

    public int? LocationId { get; set; }
    public string? LocationNameAr { get; set; }
    public string? LocationNameEn { get; set; }
    public long LicenceNumber { get; set; } = 0;

    public string? OwnerName { get; set; }
    public string? CurrentLicenseNumber { get; set; }

    // Date detail
    public TimeOnly TimeFrom { get; set; }
    public TimeOnly TimeTo { get; set; }
    public int? TotalDays { get; set; }

    // Place details
    public string RegionNameAr { get; set; }
    public string RegionNameEn { get; set; }
    public string SiteClassification { get; set; }
    public string WorkplanDocId { get; set; }
    public string ProductOwnershipDocId { get; set; }
    public string BokkEventLocationDocId { get; set; }
    public string GeneralEventPlanDocId { get; set; }
    public bool IsLocationCategoryPermenant { get; set; }

    /// <summary>
    /// اسم الجهة المالكة
    /// </summary>lic
    public string? OwningEntityName { get; set; }

    public UserProfileModel? CreationUser { get; set; }
    public ApplicantInboxRequestModel? ApplicationInbox { get; set; }

    // Application Inbox Data
    /// <summary>
    /// اسم الفعالية
    /// </summary>
    public string NameEn { get; set; }
    public string NameAr { get; set; }

    /// <summary>
    ///  اسم الجهة المنظمة باللغة العربية
    /// </summary>
    public string EntityEn { get; set; }
    public string EntityAr { get; set; }

    /// <summary>
    ///   نوع المناسبة بالعربية
    /// </summary>
    public string? ServiceNameEn { get; set; }

    public string ServiceNameAr { get; set; }
    public string ProcessInstanceId { get; set; }

    /// <summary>
    /// اسم المكان المستضيف بالانجليزية
    /// </summary>
    public string? HostPlaceEn { get; set; }

    /// <summary>
    /// اسم المكان المستضيف بالانجليزية
    /// </summary>
    public string? HostPlaceAr { get; set; }

    public DateTime? IssueDate { get; set; }

    /// <summary>
    ///  تاريخ نهاية الفاعلية
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// مسؤول التراخيص بالانجليزية
    /// </summary>
    ///
    public string? EmployeeNameAr { get; set; }
    public string? EmployeeNameEn { get; set; }

    /// <summary>
    ///  مدير التراخيص بالعربية
    /// </summary>
    public string? ManagerLicenceNameAr { get; set; }

    public string? ManagerLicenceNameEn { get; set; }

    public string? ManagerLicenceUserId { get; set; }

    public DateTime? InboxCreationDate { get; set; }
    public DateTime? InboxIssueDate { get; set; }

    /// <summary>
    ///  هل مالك الفعاليه جهه حكوميه او جهه اخري
    /// </summary>
    public bool IsEventOwnerGovernmentOrOther { get; set; }

    /// <summary>
    ///   هل داخل المملكه
    /// </summary>
    public bool IsInsideKingdom { get; set; }

    /// <summary>
    /// رقم 700 الموحد
    /// </summary>
    public string? UnifiedNumber { get; set; }

    /// <summary>
    /// اسم الجهة المالكة
    /// </summary>
    public string? OwnerEntityName { get; set; }

    /// <summary>
    /// النشاط التجاري
    /// </summary>
    public string? BusinessActivity { get; set; }

    /// <summary>
    ///اسم المسؤول
    /// </summary>
    public string? ResponsiblePersonName { get; set; }

    /// <summary>
    /// رقم الجوال
    /// </summary>
    public string? MobileNumber { get; set; }

    /// <summary>
    ///البريد الإلكتروني
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// مرفق خطاب التفويض لاقامة فعالية
    /// </summary>
    public string? AuthorizationLetterAttachmentDocId { get; set; }

    /// <summary>
    /// عدد الحضور
    /// </summary>
    public int? AttendeesNumber { get; set; }

    /// <summary>
    ///  القيمة الدفع
    /// </summary>
    public string? PaymentValue { get; set; }
    public bool? HasFees { get; set; }

    /// <summary>
    /// عدد الوظائف الدائمه
    /// </summary>
    public int? NumberOfPermanentJobs { get; set; }

    /// <summary>
    /// عدد الوظائف المؤقته
    /// </summary>
    public int? NumberOfTemporaryJobs { get; set; }

    /// <summary>
    ///   المنطقه
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    ///   المدينه
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    ///   الحى
    /// </summary>
    public string? Neighborhood { get; set; }

    /// <summary>
    ///   الشارع
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    ///   وصف الموقع
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    ///   رابط الموقع الجغرافى للفعالية
    /// </summary>
    public string? LocationLink { get; set; }

    /// <summary>
    ///  المخطط الهندسي للفعالية
    /// </summary>
    public string? EventLayoutDocId { get; set; }

    /// <summary>
    ///  مرفق عدم ممناعة البلديه / ترخيص بلدى
    /// </summary>
    public string? MunicipalLicenseDocId { get; set; }

    public int? FkStatusId { get; set; }
    public int? FKCityId { get; set; }
    public int? FKRegionId { get; set; }

    /// <summary>
    ///  أقر بأن جميع الرسوم المالية غير مستردة بعد اعتماد الترخيص
    /// </summary>
    public bool? IsFeesNonRefundableAfterApproval { get; set; }

    /// <summary>
    ///  إضافة إلى روزنامة البوابة الإلكترونية
    /// </summary>
    public bool? AddedToElectronicPortalCalendar { get; set; }

    /// <summary>
    ///  أتعهد بأن المعلومات الواردة في هذا النموذج صحيحة
    /// </summary>
    public bool? ConfirmInformationAccuracy { get; set; }

    /// <summary>
    ///  أتعهد بالالتزام بالضوابط والشروط
    /// </summary>
    public bool? AgreeToTermsAndConditions { get; set; }

    /// <summary>
    ///  تخصيص نسبة (5%) من المساحة الإجمالية لصالة المعرض الاستهلاكي بحيث تُمنح بشكل مجاني لمشاركة الأسر المنتجة والحرفيين والحرفيات السعوديين، وأن يتم التنسيق بذلك مع بنك التنمية الاجتماعية.
    /// </summary>
    public bool? AgreeAllocateSpaceForFamiliesAndArtisans { get; set; }

    /// <summary>
    /// عدد تكرار اقامه الفعاليه محليافى السنه
    /// </summary>
    public int EventLocalOccurrencesPerYear { get; set; }

    /// <summary>
    ///  عدد تكرار اقامه الفعاليه دوليا فى السنه
    /// </summary>
    public int EventUInternationalOccurrencesPerYear { get; set; }

    /// <summary>
    ///   هل الفعالية مكرره
    /// </summary>
    public bool? IsRepeated { get; set; }

    /// <summary>
    ///النشاط التجاري
    /// </summary>
    public string? ConsumptiveActivity { get; set; }

    /// <summary>
    ///اسم المسؤول
    /// </summary>
    public string? AuthorizedPersonName { get; set; }

    /// <summary>
    ///رقم الجوال
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// عدد المشاركين الدوليين
    /// </summary>
    public int InternationalParticipantsCount { get; set; }

    /// <summary>
    /// عدد المشاركين المحليين
    /// </summary>
    public int LocalParticipantsCount { get; set; }

    /// <summary>
    /// هل يوجد رعاة فعالية
    /// </summary>
    public bool? HasEventSponsors { get; set; }

    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public int? FkServiceId { get; set; }

    /// <summary>
    /// هل تعقد الفعاله فى ايام منفصله؟
    /// </summary>
    public bool? IsEventHeldOnSeparateDays { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }
    public string? CivilDefenseDocId { get; set; }
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }
    public int? NumberRegions { get; set; }
    public decimal? AmountOfRentedSpace { get; set; }
    public decimal? EventVenueSpace { get; set; }
    public required List<ServiceAttachment> ServiceAttachments { get; set; }

    public List<ConsumptiveMediaCoverageLevelModel>? ConsumptiveMediaCoverageLevels { get; set; } = new();
    public ICollection<ExhibitionPaymentMethodsModel>? ConsumptivePaymentMethods { get; set; } =
        new List<ExhibitionPaymentMethodsModel>();

    public ICollection<ConsumptiveLocalPreviousEventLocationModel> ConsumptiveLocalPreviousEventLocation { get; set; } =
        new List<ConsumptiveLocalPreviousEventLocationModel>();
    public ICollection<ConsumptiveProductModel> ConsumptiveProduct { get; set; } = new List<ConsumptiveProductModel>();
    public ICollection<ConsumptiveSideEventModel> ConsumptiveSideEvent { get; set; } =
        new List<ConsumptiveSideEventModel>();
    public ICollection<ConsumptiveSponsorsModel> ConsumptiveSponsors { get; set; } =
        new List<ConsumptiveSponsorsModel>();
    public ICollection<ConsumptiveTargetEntitiesModel> ConsumptiveTargetEntities { get; set; } =
        new List<ConsumptiveTargetEntitiesModel>();
    public ICollection<ExhibitionTargetGroupsModel>? ConsumptiveTargetGroups { get; set; } =
        new List<ExhibitionTargetGroupsModel>();

    public ICollection<ConsumptiveAttendanceTypeModel> ConsumptiveAttendanceType { get; set; } =
        new List<ConsumptiveAttendanceTypeModel>();
    public ICollection<ConsumptiveDatesModel> ConsumptiveDates { get; set; } = new List<ConsumptiveDatesModel>();
    public List<RequestActionLogModel> RequestActionLogs { get; set; }
    public CategoryModel Category { get; set; }
    public EconomicSectionModel EconomicSection { get; set; }
    public ClassificationGroupModel ClassificationGroup { get; set; }
    public List<ConsumptiveHallModel> Halls { get; set; }
    public EventManagerModel EventManager { get; set; }
    public EnumValueModel LocationCategory { get; set; }
}
