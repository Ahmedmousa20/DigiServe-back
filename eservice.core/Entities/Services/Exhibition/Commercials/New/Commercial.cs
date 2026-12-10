using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.EconomicClassification;
using core.Entities.Services.Exhibition.Commercials.Modification;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(Commercial), Schema = nameof(Exhibition))]
public class Commercial : ExhibitionRequest
{
    #region main props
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
    ///  عدد تكرار اقامه الفعاليه دوليا فى السنه
    /// </summary>
    public int EventUInternationalOccurrencesPerYear { get; set; }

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

    /// <summary>
    ///   هل يوجد محاضرات او ورش عمل مصاحبه للمعرض
    /// </summary>
    public bool? HasAssociatedLecturesOrWorkshops { get; set; }

    /// <summary>
    ///   عدد المتحدثين
    /// </summary>
    public int? SpeakersCount { get; set; }

    /// <summary>
    ///   المحاضرات والورش المصاحبة للمعرض
    /// </summary>
    public string? ExhibitionAssociatedLecturesAndWorkshops { get; set; }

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
    public string? CommercialActivity { get; set; }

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
    /// موافقة صاحب الموقع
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
    public ICollection<CommercialHall> Halls { get; set; } = new List<CommercialHall>();
    public ICollection<CommercialTargetGroups> CommercialTargetGroups { get; set; } =
        new List<CommercialTargetGroups>();
    public ICollection<CommercialRequestFiles> CommercialRequestFiles { get; set; } =
        new List<CommercialRequestFiles>();
    public ICollection<CommercialInternationalPreviousEventLocation> CommercialInternationalPreviousEventLocation { get; set; } =
        new List<CommercialInternationalPreviousEventLocation>();
    public ICollection<CommercialLocalPreviousEventLocation> CommercialLocalPreviousEventLocation { get; set; } =
        new List<CommercialLocalPreviousEventLocation>();
    public ICollection<CommercialMediaCoverageLevel> CommercialMediaCoverageLevels { get; set; } =
        new List<CommercialMediaCoverageLevel>();
    public ICollection<CommercialProduct> CommercialProduct { get; set; } = new List<CommercialProduct>();
    public ICollection<CommercialSideEvent> CommercialSideEvent { get; set; } = new List<CommercialSideEvent>();
    public ICollection<CommercialSponsors> CommercialSponsors { get; set; } = new List<CommercialSponsors>();
    public ICollection<CommercialTargetEntities> CommercialTargetEntities { get; set; } =
        new List<CommercialTargetEntities>();
    #endregion

    #region helper methods
    public void MergePlaceChanges(CommercialModification commercialModification)
    {
        if (!commercialModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = commercialModification.FKCityId.Value;
        FKLocationId = commercialModification.FKLocationId;
        FKLocationCategoryId = commercialModification.FKLocationCategoryId.Value;
        FKRegionId = commercialModification.FKRegionId.Value;
        NumberRegions = commercialModification.NumberRegions;
        IsLocationCategoryPermenant = commercialModification.IsLocationCategoryPermenant;
        BokkEventLocationDocId = commercialModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = commercialModification.GeneralEventPlanDocId;
        WorkplanDocId = commercialModification.WorkplanDocId;
        SiteOwnerApprovalDocId = commercialModification.SiteOwnerApprovalDocId;
        AmountOfRentedSpace = commercialModification.AmountOfRentedSpace;
        Neighborhood = commercialModification.Neighborhood;
        Street = commercialModification.Street;
        LocationDescription = commercialModification.LocationDescription;
        LocationLink = commercialModification.LocationLink;
        EventLayoutDocId = commercialModification.EventLayoutDocId;
        MunicipalLicenseDocId = commercialModification.MunicipalLicenseDocId;
       



        Halls.Clear();
        foreach (var modificationHall in commercialModification.Halls)
        {
            Halls.Add(new CommercialHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(CommercialModification CommercialModification)
    {
        if (!CommercialModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = CommercialModification.IssueDateGregorian;
        DueDateGregorian = CommercialModification.DueDateGregorian;
        IssueDateHijri = CommercialModification.IssueDateHijri;
        DueDateHijri = CommercialModification.DueDateHijri;
        TimeFrom = CommercialModification.TimeFrom;
        TimeTo = CommercialModification.TimeTo;
    }

    public void MergeNameChanges(CommercialModification CommercialModification)
    {
        NameAr = CommercialModification.NameAr;
        NameEn = CommercialModification.NameEn;
        ShortName = CommercialModification.ShortName;
    }
    #endregion
}
