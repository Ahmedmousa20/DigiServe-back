using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.Master;

namespace core.Entities.Services.Exhibition;

public class EditedExhibitionRequest : TransactionEntityBase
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

    /// <summary>
    ///   لمعرفه هل تصنيف الموقع تابع للدائم او للمؤقت
    /// </summary>
    public bool IsLocationCategoryPermenant { get; set; }
    public int FKLinkedAccountId { get; set; }

    #endregion

    #region one relations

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

    [ForeignKey(nameof(FKLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }
    #endregion
}
