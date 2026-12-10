using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.EconomicClassification;
using core.Entities.Services.Exhibition.Consumptives.Modification;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(Consumptive), Schema = nameof(Exhibition))]
public class Consumptive : ExhibitionRequest
{
    #region main props

    // <summary>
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
    /// عدد الحضور
    /// </summary>
    public int AttendeesNumber { get; set; }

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

    /// <summary>
    /// مقدار المساحة المستاجرة
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }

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
    /// جهة مستهدفة أخرى
    /// </summary>
    public string? OtherTargetEntity { get; set; }

    ///// <summary>
    /////   هل يوجد محاضرات او ورش عمل مصاحبه للمعرض
    ///// </summary>
    //public bool? HasAssociatedLecturesOrWorkshops { get; set; }

    ///// <summary>
    /////   عدد المتحدثين
    ///// </summary>
    //public int? SpeakersCount { get; set; }

    ///// <summary>
    /////   المحاضرات والورش المصاحبة للمعرض
    ///// </summary>
    //public string? ExhibitionAssociatedLecturesAndWorkshops { get; set; }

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
    public string? ConsumptiveActivity { get; set; }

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

    /// <summary>
    /// هل تعقد الفعاله فى ايام منفصله؟
    /// </summary>
    public bool? IsEventHeldOnSeparateDays { get; set; }

    /// <summary>
    /// اجمالى عدد الايام
    /// </summary>
    public int? TotalDays { get; set; }

    /// <summary>
    ///  طريقة دفع اخري
    /// </summary>
    public string? OtherPaymentMethod { get; set; }

    /// <summary>
    ///  اجمالى الرسوم المدفوعه
    /// </summary>
    public string? TotalPaymentValue { get; set; }
    public bool AgreeAllocateSpaceForFamiliesAndArtisans { get; set; }

    /// <summary>
    ///   منتجات اخري
    /// </summary>
    public string? OtherProduct { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }
    #endregion

    #region
    [ForeignKey(nameof(FKEconomicSectionId))]
    public EconomicSection EconomicSection { get; set; }

    [ForeignKey(nameof(FKClassificationGroupId))]
    public ClassificationGroup ClassificationGroup { get; set; }

    [ForeignKey(nameof(FKCategoryId))]
    public Category Category { get; set; }

    #endregion

    #region many relations
    public ICollection<ConsumptiveHall> Halls { get; set; } = new List<ConsumptiveHall>();
    public ICollection<ConsumptiveTargetGroups> ConsumptiveTargetGroups { get; set; } =
        new List<ConsumptiveTargetGroups>();
    public ICollection<ConsumptiveLocalPreviousEventLocation> ConsumptiveLocalPreviousEventLocation { get; set; } =
        new List<ConsumptiveLocalPreviousEventLocation>();
    public ICollection<ConsumptiveMediaCoverageLevel> ConsumptiveMediaCoverageLevels { get; set; } =
        new List<ConsumptiveMediaCoverageLevel>();
    public ICollection<ConsumptiveProduct> ConsumptiveProduct { get; set; } = new List<ConsumptiveProduct>();
    public ICollection<ConsumptiveSideEvent> ConsumptiveSideEvent { get; set; } = new List<ConsumptiveSideEvent>();
    public ICollection<ConsumptiveSponsors> ConsumptiveSponsors { get; set; } = new List<ConsumptiveSponsors>();
    public ICollection<ConsumptiveTargetEntities> ConsumptiveTargetEntities { get; set; } =
        new List<ConsumptiveTargetEntities>();
    public ICollection<ConsumptiveDates> ConsumptiveDates { get; set; } = new List<ConsumptiveDates>();
    public ICollection<ConsumptiveAttendanceType> ConsumptiveAttendanceType { get; set; } =
        new List<ConsumptiveAttendanceType>();
    public ICollection<ConsumptivePaymentMethods> ConsumptivePaymentMethods { get; set; } =
        new List<ConsumptivePaymentMethods>();

    #endregion

    #region helper methods
    public void MergePlaceChanges(ConsumptiveModification ConsumptiveModification)
    {
        if (!ConsumptiveModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = ConsumptiveModification.FKCityId.Value;
        FKLocationId = ConsumptiveModification.FKLocationId ?? null;
        FKLocationCategoryId = ConsumptiveModification.FKLocationCategoryId.Value;
        FKRegionId = ConsumptiveModification.FKRegionId.Value;
        NumberRegions = ConsumptiveModification.NumberRegions;
        BokkEventLocationDocId = ConsumptiveModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = ConsumptiveModification.GeneralEventPlanDocId;
        IsLocationCategoryPermenant = ConsumptiveModification.IsLocationCategoryPermenant;
        AmountOfRentedSpace = ConsumptiveModification.AmountOfRentedSpace;
        Neighborhood = ConsumptiveModification.Neighborhood;
        Street = ConsumptiveModification.Street;
        LocationDescription = ConsumptiveModification.LocationDescription;
        LocationLink = ConsumptiveModification.LocationLink;
        EventLayoutDocId = ConsumptiveModification.EventLayoutDocId;
        WorkplanDocId = ConsumptiveModification.WorkplanDocId;
        // modifications saved before the column existed have no municipal file; keep the current one
        MunicipalLicenseDocId = ConsumptiveModification.MunicipalLicenseDocId ?? MunicipalLicenseDocId;
        SiteOwnerApprovalDocId = ConsumptiveModification.Consumptive.SiteOwnerApprovalDocId;
        







        Halls.Clear();
        foreach (var modificationHall in ConsumptiveModification.Halls)
        {
            Halls.Add(new ConsumptiveHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(ConsumptiveModification ConsumptiveModification)
    {
        if (!ConsumptiveModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        TimeFrom = ConsumptiveModification.TimeFrom;
        TimeTo = ConsumptiveModification.TimeTo;
        IssueDateGregorian = ConsumptiveModification.IssueDateGregorian;
        DueDateGregorian = ConsumptiveModification.DueDateGregorian;
        IssueDateHijri = ConsumptiveModification.IssueDateHijri;
        DueDateHijri = ConsumptiveModification.DueDateHijri;
    }

    public void MergeNameChanges(ConsumptiveModification ConsumptiveModification)
    {
        NameAr = ConsumptiveModification.NameAr;
        NameEn = ConsumptiveModification.NameEn;
        ShortName = ConsumptiveModification.ShortName;
    }
    #endregion
}
