using Core.Entities;

namespace core.Models.services.Summit.Modification;

public class SummitModificationRequestModel : TransactionEntityBaseWithoutReleations
{
    #region main props
    public string RequestNumber { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    ///الاسم باللغة العربية
    /// </summary>
    public string? NameAr { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDate { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDate { get; set; }
    public TimeOnly TimeFrom { get; set; }
    public TimeOnly TimeTo { get; set; }

    /// <summary>
    ///  مدير الفعالية
    /// </summary>
    public int FKEventManagerId { get; set; }

    /// <summary>
    ///  تصنيف الموقع
    /// </summary>
    public int? FKLocationCategoryId { get; set; }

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
    public int NumberRegions { get; set; }

    /// <summary>
    /// الخدمة المطلوبة
    /// </summary>
    public int FKServiceId { get; set; }

    #endregion
}
