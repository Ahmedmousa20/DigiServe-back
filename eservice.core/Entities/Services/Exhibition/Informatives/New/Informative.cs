using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Exhibition.Informatives.Modification;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(Informative), Schema = nameof(Exhibition))]
public class Informative : ExhibitionRequest
{
    #region main props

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
    ///  اسم الفئة
    /// </summary>
    public string? GroupName { get; set; }

    /// <summary>
    ///  القيمة الدفع
    /// </summary>
    public string? PaymentValue { get; set; }

    /// <summary>
    ///  طريقة دفع اخري
    /// </summary>
    public string? OtherPaymentMethod { get; set; }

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
    /// اثبات وكالة /ملكية المنتج
    /// </summary>
    public string? ProductOwnershipDocId { get; set; }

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

    public bool HasFees { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }
    #endregion

    #region many relations
    public ICollection<ProductServiceType> ProductServiceType { get; set; }
    public ICollection<InformativeHall> Halls { get; set; } = new List<InformativeHall>();
    public ICollection<InformativeTargetGroups> InformativeTargetGroups { get; set; } =
        new List<InformativeTargetGroups>();
    public ICollection<InformativePaymentMethods> InformativePaymentMethods { get; set; } =
        new List<InformativePaymentMethods>();
    public ICollection<InformativeRequestFiles>? InformativeRequestFiles { get; set; } =
        new List<InformativeRequestFiles>();
    public ICollection<InformativeMediaCoverageLevel> InformativeMediaCoverageLevels { get; set; } =
        new List<InformativeMediaCoverageLevel>();
    #endregion

    public void MergePlaceChanges(InformativeModification informativeModification)
    {
        if (!informativeModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = informativeModification.FKCityId.Value;
        FKLocationId = informativeModification.FKLocationId;
        FKLocationCategoryId = informativeModification.FKLocationCategoryId.Value;
        FKRegionId = informativeModification.FKRegionId.Value;
        NumberRegions = informativeModification.NumberRegions;
        IsLocationCategoryPermenant = informativeModification.IsLocationCategoryPermenant;
        BokkEventLocationDocId = informativeModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = informativeModification.GeneralEventPlanDocId;
        WorkplanDocId = informativeModification.WorkplanDocId;
        Neighborhood = informativeModification.Neighborhood;
        Street = informativeModification.Street;
        LocationDescription = informativeModification.LocationDescription;
        LocationLink = informativeModification.LocationLink;
        EventLayoutDocId = informativeModification.EventLayoutDocId;
        WorkplanDocId = informativeModification.WorkplanDocId;
        MunicipalLicenseDocId = informativeModification.MunicipalLicenseDocId;
        ProductOwnershipDocId = informativeModification.ProductOwnershipDocId;
        SiteOwnerApprovalDocId = informativeModification.SiteOwnerApprovalDocId;
        Halls.Clear();

        foreach (var modificationHall in informativeModification.Halls)
        {
            Halls.Add(new InformativeHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(InformativeModification informativeModification)
    {
        if (!informativeModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = informativeModification.IssueDateGregorian;
        DueDateGregorian = informativeModification.DueDateGregorian;
        IssueDateHijri = informativeModification.IssueDateHijri;
        DueDateHijri = informativeModification.DueDateHijri;
        TimeFrom = informativeModification.TimeFrom;
        TimeTo = informativeModification.TimeTo;
    }

    public void MergeNameChanges(InformativeModification informativeModification)
    {
        NameAr = informativeModification.NameAr;
        NameEn = informativeModification.NameEn;
    }
}
