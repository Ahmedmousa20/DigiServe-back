using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public class WriteCapabilitiesHeadquarterRegistrationDataModel
{
    public int? EntityTypeId { get; set; }

    public int? SubTypeId { get; set; }

    public int? FkOwnershipId { get; set; }

    /// <summary>
    /// الرقم الموحد للمنشأة
    /// </summary>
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
    [StringLength(250)]
    public string? BioAr { get; set; }

    /// <summary>
    /// نبذة تسويقية بالنجليزية
    /// </summary>
    [StringLength(250)]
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


}
