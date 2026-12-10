namespace core.Entities.Services.Exhibition.Awarenesses.New;

public class Awareness : ExhibitionRequest
{
    #region main props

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
    public string GroupName { get; set; }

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
    /// عدد المناطق المخصصه للعرض
    /// </summary>
    public int? NumberOfDisplayAreas { get; set; }

    /// <summary>
    ///  مساحة مقر الفعالية
    /// </summary>
    public decimal? EventVenueSpace { get; set; }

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
    ///   رابط الموقع الجغرافى للفعالية
    /// </summary>
    public string? FkTypeOfAttendance { get; set; }
    #endregion

    #region many relations
    public ICollection<AwarenessProductServiceType> ProductServiceType { get; set; }
    public ICollection<AwarenessHall> Halls { get; set; } = new List<AwarenessHall>();
    public ICollection<AwarenessTargetGroups> AwarenessTargetGroups { get; set; } = new List<AwarenessTargetGroups>();
    public ICollection<AwarenessPaymentMethods> AwarenessPaymentMethods { get; set; } =
        new List<AwarenessPaymentMethods>();

    #endregion
}
