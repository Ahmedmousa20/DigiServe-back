using System.ComponentModel.DataAnnotations;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Models.Admin.Lookup;
using Core.Entities;

namespace core.Models.Services.Meetings.Gatherings.Modification.ReadModels;

public class GatheringModificationReadModel : TransactionEntityBase, IModelMarker
{
    public int Id { get; set; }

    public string RequestNumber { get; set; }

    public string ApplicationNumber { get; set; }

    /// <summary>
    ///  المنطقة
    /// </summary>
    public int FKRegionId { get; set; }

    /// <summary>
    ///  المدينة
    /// </summary>
    public int FKCityId { get; set; }

    /// <summary>
    ///  تصنيف الموقع
    /// </summary>
    public int FKLocationCategoryId { get; set; }

    /// <summary>
    /// الموقع
    /// </summary>
    public int FKLocationId { get; set; }

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public double NumberRegions { get; set; }

    /// <summary>
    /// مقدار المساحة المستأجرة
    /// </summary>
    public double AmountOfRentedArea { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    [StringLength(250)]
    public string NameEn { get; set; }

    /// <summary>
    ///الاسم باللغة العربية
    /// </summary>
    [StringLength(250)]
    public string NameAr { get; set; }

    /// <summary>
    /// الاسم المختصر
    /// </summary>
    [StringLength(250)]
    public string ShortName { get; set; }

    /// <summary>
    ///  وصف الموضوع
    /// </summary>
    [StringLength(4000)]
    public string Note { get; set; }

    /// <summary>
    ///   سبب التعديل
    /// </summary>
    [StringLength(4000)]
    public string EditResone { get; set; }

    /// <summary>
    ///  الموعد من
    /// </summary>
    public DateTime IssueAppointment { get; set; }

    /// <summary>
    ///  الموعد الي
    /// </summary>
    public DateTime DueAppointment { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    public bool IsActive { get; set; }

    public LookupModel City { get; set; }

    public LookupModel Region { get; set; }

    public LookupModel LocationCategory { get; set; }

    public CapabilitiesHeadquarter Location { get; set; }
}
