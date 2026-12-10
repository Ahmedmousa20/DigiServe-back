using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.Setting;

namespace core.Entities.Accounts.CapabilitiesHeadquarters;

[Table(nameof(CapabilitiesHeadquarter), Schema = nameof(Accounts))]
public sealed class CapabilitiesHeadquarter : TransactionEntityBase
{
    /// <summary>
    /// الحساب المرتبط بالشركة
    /// </summary>
    public int FkLinkedAccountId { get; set; }

    public int? FkOwnershipId { get; set; }

    /// <summary>
    /// الرقم الموحد للمنشأة
    /// </summary>
    [StringLength(50)]
    public string? UnionNumber { get; set; }

    /// <summary>
    /// اسم المقر / نوع الحساب التجاري بالعربية
    /// </summary>
    [StringLength(250)]
    public string? NameAr { get; set; }

    /// <summary>
    /// اسم المقر / نوع الحساب التجاري بالانجليزية
    /// </summary>
    [StringLength(250)]
    public string? NameEn { get; set; }

    /// <summary>
    /// نوع النشاط التجاري
    /// </summary>
    [StringLength(250)]
    public string? CommercialActivityType { get; set; }

    /// <summary>
    /// مصدر السجل التجاري
    /// </summary>
    [StringLength(250)]
    public string? SourceOfCommercialLicense { get; set; }

    /// <summary>
    ///  بالعربي اسم المدير التنفيذي
    /// </summary>
    [StringLength(250)]
    public string? CEONameAr { get; set; }

    /// <summary>
    ///  اسم المدير التنفيذي بالانجليزية
    /// </summary>
    [StringLength(250)]
    public string? CEONameEn { get; set; }

    /// <summary>
    /// رقم الهوية
    /// </summary>
    [StringLength(250)]
    public string? SSN { get; set; }

    /// <summary>
    /// تاريخ بداية التسجيل
    /// </summary>
    public DateTime? IssueDate { get; set; }

    /// <summary>
    /// تاريخ نهاية التسجيل
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// الاسم الترويجي
    /// </summary>
    public string? PromotionalName { get; set; }

    /// <summary>
    ///  نوع المقر المستضيف
    /// </summary>
    public int? FKTypeId { get; set; }

    /// <summary>
    /// تصنيف المنشأة
    /// </summary>
    public int? FKCategoryId { get; set; }

    /// <summary>
    /// التصنيف الفرعي
    /// </summary>
    public int? FKSubCategoryId { get; set; }

    /// <summary>
    ///  المساحة الكلية للمنشأة
    /// </summary>
    public double? TotalArea { get; set; }

    /// <summary>
    /// المساحة الكلية للاستقبال
    /// </summary>
    public double? TotalReceptionArea { get; set; }

    /// <summary>
    ///  عدد مواقف السيارات
    /// </summary>
    public int? NumberParkingSpaces { get; set; }

    /// <summary>
    /// نبذة تسويقية بالعربي
    /// </summary>
    [StringLength(4000)]
    public string? BioAr { get; set; }

    /// <summary>
    /// نبذة تسويقية بالنجليزية
    /// </summary>
    [StringLength(4000)]
    public string? BioEn { get; set; }

    /// <summary>
    ///  مرفق تسويقي
    /// </summary>
    public string? MarketingDocId { get; set; }

    /// <summary>
    ///  شهادة مرفق الملكية
    /// </summary>
    public string? OwnershipCertificateDocId { get; set; }

    /// <summary>
    /// رقم رخصة بلدي
    /// </summary>
    [StringLength(250)]
    public string? MyCountryLicenseNumber { get; set; }

    /// <summary>
    /// مرفق رخصة بلدي
    /// </summary>
    public string? MyCountryLicenseDocId { get; set; }

    /// <summary>
    /// رقم رخصة سلامة
    /// </summary>
    [StringLength(250)]
    public string? SafetyLicenseNumber { get; set; }

    /// <summary>
    /// مرفق  رخصة سلامة
    /// </summary>
    public string? SafetyLicenseDocId { get; set; }

    /// <summary>
    ///  رقم رخصة السياحة
    /// </summary>
    [StringLength(250)]
    public string? TouristLicenseNumber { get; set; }

    /// <summary>
    /// مرفق رخصة السياحة
    /// </summary>
    public string? TouristLicenseDocId { get; set; }

    /// <summary>
    /// تاريخ انتهاء رخصة السياحة
    /// </summary>
    public DateTime? TourismDueDate { get; set; }

    /// <summary>
    /// المساحة الاجمالية للفندق
    /// </summary>
    public double? TotalRantedArea { get; set; }

    /// <summary>
    /// عدد الغرف
    /// </summary>
    public int? RoomsCount { get; set; }

    /// <summary>
    /// عدد النجوم
    /// </summary>
    public int? StarsCount { get; set; }

    /// <summary>
    /// البريد الالكتروني للمنشأة
    /// </summary>
    [StringLength(250)]
    public string? Email { get; set; }

    /// <summary>
    /// رقم هاتف المنشأة
    /// </summary>
    [StringLength(250)]
    public string? Phone { get; set; }

    /// <summary>
    /// رقم المبني
    /// </summary>
    [StringLength(250)]
    public string? BuildingNumber { get; set; }

    /// <summary>
    ///  الرمز البريدي
    /// </summary>
    [StringLength(250)]
    public string? PostalCode { get; set; }

    /// <summary>
    /// الحي
    /// </summary>
    [StringLength(250)]
    public string? Destrict { get; set; }

    /// <summary>
    /// الشارع
    /// </summary>
    [StringLength(250)]
    public string? Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public int FKCityId { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    [StringLength(250)]
    public string? SubNumber { get; set; }

    /// <summary>
    /// العنوان الفرعي
    /// </summary>
    [StringLength(250)]
    public string ShortAddress { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    [StringLength(1024)]
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// التعهد والموافقة بالشروط والاحكام
    /// </summary>
    public bool RulesAndConditionsAcceptance { get; set; }

    [ForeignKey(nameof(FkLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }

    [ForeignKey(nameof(FKTypeId))]
    public EnumValue? Type { get; set; }

    [ForeignKey(nameof(FkOwnershipId))]
    public EnumValue? Ownership { get; set; }

    [ForeignKey(nameof(FKCategoryId))]
    public EnumValue? Category { get; set; }

    [ForeignKey(nameof(FKSubCategoryId))]
    public SubEnumValue? SubCategory { get; set; }

    // The venue city must live in the same id space the request pages filter by:
    // region -> city comes from SubLookup everywhere else in the system (e.g. ApplicationInboxRequest).
    [ForeignKey(nameof(FKCityId))]
    public SubLookup? City { get; set; }
    public ICollection<Hall> Halls { get; set; } = new List<Hall>();
}
