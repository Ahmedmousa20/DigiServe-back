using System.ComponentModel.DataAnnotations;
using Core.Entities.Auth;
using core.Entities.services;
using core.Entities.Services;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.EconomicClassification;
using core.Models.Payments;
using core.Models.services;
using core.Models.Services.RequestActionLogs;
using core.Models.services.Summit;
using core.Models.Services.Summit.AccompanyingCommercial;
using core.Models.Services.Summit.AccompanyingConsumptives;
using Core.Models.Setting;

namespace core.Models.Services.Summit.Modification;

public class SummitDetailsModel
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
    public DateTime IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }

    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string LicenseTypeAr { get; set; }
    public string LicenseTypeEn { get; set; }
    public int AmountOfRentedSpaceForParticipants { get; set; }
    public string CityNameAr { get; set; }
    public string CityNameEn { get; set; }
    public string ShortName { get; set; }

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
    public string Website { get; set; }

    public int? LocationId { get; set; }
    public string LocationNameAr { get; set; }
    public string LocationNameEn { get; set; }
    public string OwnerName { get; set; }
    public string CurrentLicenseNumber { get; set; }
    public long LicenceNumber { get; set; } = 0;

    // Date detail
    public TimeOnly TimeFrom { get; set; }
    public TimeOnly TimeTo { get; set; }
    public int TotalDays { get; set; }

    // Place details
    public string RegionNameAr { get; set; }
    public string RegionNameEn { get; set; }
    public string SiteClassification { get; set; }
    public string WorkplanDocId { get; set; }
    public string ProductOwnershipDocId { get; set; }
    public string BokkEventLocationDocId { get; set; }
    public string GeneralEventPlanDocId { get; set; }
    public bool IsLocationCategoryPermenant { get; set; }
    public UserProfile? CreationUser { get; set; }
    public ApplicationInboxRequest? ApplicationInbox { get; set; }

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
    /// عدد الحضور المحليين
    /// </summary>
    public int? LocalAttendeesNumber { get; set; }
    public bool HasAccompanyingExhibition { get; set; }

    /// <summary>
    /// عدد الحضور الدوليين
    /// </summary>
    public int? InternationalAttendeesNumber { get; set; }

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
    /// اسم الجهة المالكة
    /// </summary>
    public string? OwningEntityName { get; set; }

    /// <summary>
    ///النشاط التجاري
    /// </summary>
    public string? CommercialActivity { get; set; }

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

    public string? ParentApplicationNumber { get; set; }

    // step 7

    /// <summary>
    /// عدد المشاركين الرجال المحليين (المتحدثين)
    /// </summary>
    public int? LocalMaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين الرجال الدوليين (المتحدثين)
    /// </summary>
    public int? InternationalMaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين النساء المحليين (المتحدثين)
    /// </summary>
    public int? LocalFemaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين النساء الدوليين (المتحدثين)
    /// </summary>
    public int? InternationalFemaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد الدول المشاركة بالفعالية لكلا من المتحدث | الراعي
    /// </summary>
    public int? ParticipatingCountriesCountForSpeakerOrSponsor { get; set; }

    /// <summary>
    /// هل هناك متحدثين من المسجلين بالهيئة
    /// </summary>
    public bool? HasRegisteredAuthoritySpeakers { get; set; }

    /// <summary>
    /// هل هناك متحدثين خارجيين
    /// </summary>
    public bool? HasExternalSpeakers { get; set; }

    /// <summary>
    ///  ملف المتحدثين الخارجيين
    /// </summary>
    public string? ExternalSpeakersDocId { get; set; }

    /// <summary>
    ///   وصف الموضوع
    /// </summary>
    public string? TopicDescription { get; set; } = default!;

    /// <summary>
    ///  مساحة مقر الفعالية
    /// </summary>
    public decimal? EventVenueSpace { get; set; }

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public int? NumberRegions { get; set; }

    /// <summary>
    /// هل يوجد معرض مصاحب للفعالية خاص بالرعاة والمشاركين والداعمين فقط
    /// </summary>
    public bool HasSponsorsAndParticipantsExhibition { get; set; }

    /// <summary>
    /// عدد الجهات العارضة داخل المملكة
    /// </summary>
    public int? LocalExhibitorsCount { get; set; }

    /// <summary>
    /// عدد الجهات العارضة خارج المملكة
    /// </summary>
    public int? InternationalExhibitorsCount { get; set; }

    /// <summary>
    /// المساحة الاجمالية المخطط تأجيرها للمعرض التجاري بالمتر المربع
    /// </summary>
    public decimal? TotalPlannedAllocatedArea { get; set; }

    /// <summary>
    ///  المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }
    public string? OtherTargetEntity { get; set; }

    /// <summary>
    /// عدد الحضور الرجالي المحلي
    /// </summary>
    public int LocalMenAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور النسائي المحلي
    /// </summary>
    public int LocalWomenAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور الرجالي الدولي
    /// </summary>
    public int InternationalMenAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور النسائي الدولي
    /// </summary>
    public int InternationalWomenAttendeesNumber { get; set; }

    /// <summary>
    ///   هل يوجد محاضرات او ورش عمل مصاحبه للمعرض
    /// </summary>
    public bool? HasAssociatedLecturesOrWorkshops { get; set; }
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }

    public bool IsLocalEvent { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }

    public ApplicantInboxRequestModel? ApplicationInboxRequest { get; set; }

    public required List<ServiceAttachment> ServiceAttachments { get; set; }

    public List<SummitMediaCoverageLevelModel>? SummitMediaCoverageLevels { get; set; } = new();
    public ICollection<SummitPaymentMethodsModel>? SummitPaymentMethods { get; set; } =
        new List<SummitPaymentMethodsModel>();

    public ICollection<SummitInternationalPreviousEventLocationModel> SummitInternationalPreviousEventLocation { get; set; } =
        new List<SummitInternationalPreviousEventLocationModel>();
    public ICollection<SummitLocalPreviousEventLocationModel> SummitLocalPreviousEventLocation { get; set; } =
        new List<SummitLocalPreviousEventLocationModel>();
    public ICollection<SummitSideEventModel> SummitSideEvent { get; set; } = new List<SummitSideEventModel>();
    public ICollection<SummitSponsorsModel> SummitSponsors { get; set; } = new List<SummitSponsorsModel>();
    public ICollection<SummitTargetEntitiesModel> SummitTargetEntities { get; set; } =
        new List<SummitTargetEntitiesModel>();
    public ICollection<SummitTargetGroupsModel> SummitTargetGroups { get; set; } = new List<SummitTargetGroupsModel>();
    public ICollection<SummitExternalSpeakerModel> SummitExternalSpeaker { get; set; } =
        new List<SummitExternalSpeakerModel>();
    public ICollection<SummitInternalSpeakerModel> SummitInternalSpeaker { get; set; } =
        new List<SummitInternalSpeakerModel>();

    public ICollection<SummitParticipatingCountriesModel> SummitParticipatingCountries { get; set; } =
        new List<SummitParticipatingCountriesModel>();

    public string? OtherProduct { get; set; }

    public ICollection<AccompanyingConsumptiveProductModel> AccompanyingConsumptiveProducts { get; set; } =
        new List<AccompanyingConsumptiveProductModel>();

    /// <summary>
    /// منتجات المعرض التجاري المصاحب (نوع المنتج ونسبة المشاركة)
    /// </summary>
    public ICollection<AccompanyingCommercialProductModel> AccompanyingCommercialProducts { get; set; } =
        new List<AccompanyingCommercialProductModel>();
    public List<RequestActionLogModel> RequestActionLogs { get; set; }

    public CategoryModel Category { get; set; }
    public EconomicSectionModel EconomicSection { get; set; }
    public ClassificationGroupModel ClassificationGroup { get; set; }
    public List<SummitHallModel> Halls { get; set; }
    public EventManagerModel EventManager { get; set; }
    public EnumValueModel LocationCategory { get; set; }
    public ReadCapabilitiesHeadquarterModel Location { get; set; }
}
