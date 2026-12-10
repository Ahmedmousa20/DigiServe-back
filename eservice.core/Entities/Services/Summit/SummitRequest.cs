using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Master;

namespace core.Entities.Services.Summit;

[NotMapped]
public class SummitRequest : TermsAndConditionsAgreement
{
    #region main props
    public string RequestNumber { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    [StringLength(250)]
    public string? NameEn { get; set; }

    /// <summary>
    ///الاسم باللغة العربية
    /// </summary>
    [StringLength(250)]
    public string? NameAr { get; set; }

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

    /// <summary>
    ///  مدير الفعالية
    /// </summary>
    public int FKEventManagerId { get; set; }

    /// <summary>
    ///  تصنيف الموقع
    /// </summary>
    public int? FKLocationCategoryId { get; set; }

    /// <summary>
    ///   لمعرفه هل تصنيف الموقع تابع للدائم او للمؤقت
    /// </summary>
    public bool IsLocationCategoryPermenant { get; set; }

    /// <summary>
    ///  المنطقة
    /// </summary>
    public int? FKRegionId { get; set; }

    /// <summary>
    ///  المدينة
    /// </summary>
    public int? FKCityId { get; set; }

    /// <summary>
    /// اسم الموقع
    /// </summary>
    public int? FKLocationId { get; set; }

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public int? NumberRegions { get; set; }

    /// <summary>
    /// الخدمة المطلوبة
    /// </summary>
    public int FKServiceId { get; set; }

    [StringLength(50)]
    public string ProcessInstanceId { get; set; }

    /// <summary>
    ///  هل مالك الفعاليه جهه حكوميه او جهه اخري
    /// </summary>
    public bool IsEventOwnerGovernmentOrOther { get; set; }

    /// <summary>
    ///   هل داخل المملكه
    /// </summary>
    public bool? IsInsideKingdom { get; set; }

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
    /// مرفق خطاب التفويض لاقامة فعالية
    /// </summary>
    public string? AuthorizationLetterAttachmentDocId { get; set; }

    /// <summary>
    ///  القسم
    /// </summary>
    public int FKEconomicSectionId { get; set; }

    /// <summary>
    ///  المجموعه
    /// </summary>
    public int FKClassificationGroupId { get; set; }

    /// <summary>
    ///  الفئه
    /// </summary>
    public int FKCategoryId { get; set; }

    /// <summary>
    ///  الوصف الترويجي باللغة العربية
    /// </summary>
    public string DescriptionAr { get; set; }

    /// <summary>
    ///  الوصف الترويجي باللغة الانجليزية
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// الاهداف
    /// </summary>
    public string Goals { get; set; }

    /// <summary>
    /// عدد الحضور المحليين
    /// </summary>
    public int LocalAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور الدوليين
    /// </summary>
    public int InternationalAttendeesNumber { get; set; }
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
    /// هل الفعاليه محلي؟
    /// </summary>
    public bool IsLocalEvent { get; set; }

    /// <summary>
    ///  اسم الفئة
    /// </summary>
    public string? GroupName { get; set; }

    /// <summary>
    ///  القيمة الدفع
    /// </summary>
    public string? PaymentValue { get; set; }

    /// <summary>
    ///  الموعد من
    /// </summary>
    public TimeOnly TimeFrom { get; set; }

    /// <summary>
    ///  الموعد الى
    /// </summary>
    public TimeOnly TimeTo { get; set; }

    /// <summary>
    /// عدد الوظائف الدائمه
    /// </summary>
    public int? NumberOfPermanentJobs { get; set; }

    /// <summary>
    /// عدد الوظائف المؤقته
    /// </summary>
    public int? NumberOfTemporaryJobs { get; set; }

    /// <summary>
    /// خطة العمل
    /// </summary>
    public string? WorkplanDocId { get; set; }

    /// <summary>
    /// حجز موقع الفعالية
    /// </summary>
    public string? BokkEventLocationDocId { get; set; }

    /// <summary>
    /// المخطط العام للفعالية
    /// </summary>
    public string? GeneralEventPlanDocId { get; set; }

    /// <summary>
    /// عدد المناطق المخصصه للعرض
    /// </summary>
    public int? NumberOfDisplayAreas { get; set; }

    /// <summary>
    ///  مساحة مقر الفعالية
    /// </summary>
    public decimal? EventVenueSpace { get; set; }

    public bool HasFees { get; set; }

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
    ///  الاسم المختصر
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    ///  الموقع الالكتروني
    /// </summary>
    public string Website { get; set; }

    /// <summary>
    /// عدد تكرار اقامه الفعاليه محليافى السنه
    /// </summary>
    public int EventLocalOccurrencesPerYear { get; set; }

    /// <summary>
    ///  عدد تكرار اقامه الفعاليه دوليا فى السنه
    /// </summary>
    public int EventUInternationalOccurrencesPerYear { get; set; }

    /// <summary>
    /// هل يوجد رعاة فعالية
    /// </summary>
    public bool? HasEventSponsors { get; set; }

    /// <summary>
    /// جهة مستهدفة أخرى
    /// </summary>
    public string? OtherTargetEntity { get; set; }

    /// <summary>
    ///   هل يوجد محاضرات او ورش عمل مصاحبه للمعرض
    /// </summary>
    public bool? HasAssociatedLecturesOrWorkshops { get; set; }

    /// <summary>
    ///   عد المتحدثين
    /// </summary>
    public int? SpeakersCount { get; set; }

    /// <summary>
    ///   المحاضرات والورش المصاحبة للمعرض
    /// </summary>
    public string? SummitAssociatedLecturesAndWorkshops { get; set; }

    /// <summary>
    ///   وصف الموضوع
    /// </summary>
    public string? TopicDescription { get; set; } = default!;

    /// <summary>
    ///   هل الفعالية مكرره
    /// </summary>
    public bool? IsRepeated { get; set; }

    /// <summary>
    /// اسم الجهة المالكة
    /// </summary>lic
    public string? OwningEntityName { get; set; }

    /// <summary>
    ///النشاط التجاري
    /// </summary>
    public string? AccompanyingActivity { get; set; }

    /// <summary>
    ///اسم المسؤول
    /// </summary>
    public string? AuthorizedPersonName { get; set; }

    /// <summary>
    ///البريد الإلكتروني
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    ///رقم الجوال
    /// </summary>
    public string? PhoneNumber { get; set; }
    public int FKLinkedAccountId { get; set; }

    #region step 7
    /// <summary>
    /// عدد المشاركين الرجال المحليين (المتحدثين)
    /// </summary>
    public int LocalMaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين الرجال الدوليين (المتحدثين)
    /// </summary>
    public int InternationalMaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين النساء المحليين (المتحدثين)
    /// </summary>
    public int LocalFemaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين النساء الدوليين (المتحدثين)
    /// </summary>
    public int InternationalFemaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد الدول المشاركة بالفعالية لكلا من المتحدث | الراعي
    /// </summary>
    public int ParticipatingCountriesCountForSpeakerOrSponsor { get; set; }

    /// <summary>
    /// هل هناك متحدثين من المسجلين بالهيئة
    /// </summary>
    public bool HasRegisteredAuthoritySpeakers { get; set; }

    /// <summary>
    /// هل هناك متحدثين خارجيين
    /// </summary>
    public bool HasExternalSpeakers { get; set; }

    /// <summary>
    ///  ملف المتحدثين الخارجيين
    /// </summary>
    public string? ExternalSpeakersDocId { get; set; }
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

    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }


    #endregion

    #endregion


    #region one relations

    [ForeignKey(nameof(FKEventManagerId))]
    public EventManager EventManager { get; set; }

    [ForeignKey(nameof(FKLocationCategoryId))]
    public EnumValue LocationCategory { get; set; }

    [ForeignKey(nameof(FKRegionId))]
    public LookUp RegionObject { get; set; }

    [ForeignKey(nameof(FKCityId))]
    public SubLookup CityObject { get; set; }

    [ForeignKey(nameof(FKLocationId))]
    public CapabilitiesHeadquarter Location { get; set; }

    [ForeignKey(nameof(FKServiceId))]
    public Service Service { get; set; }

    [ForeignKey(nameof(FKEconomicSectionId))]
    public EconomicSection EconomicSection { get; set; }

    [ForeignKey(nameof(FKClassificationGroupId))]
    public ClassificationGroup ClassificationGroup { get; set; }

    [ForeignKey(nameof(FKCategoryId))]
    public Category Category { get; set; }

    [ForeignKey(nameof(FKLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }
    #endregion
}
