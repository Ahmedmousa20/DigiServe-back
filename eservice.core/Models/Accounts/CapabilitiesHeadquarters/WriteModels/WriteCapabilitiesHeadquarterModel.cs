namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public sealed record WriteCapabilitiesHeadquarterModel : IModelMarker
{
    public int Id { get; set; }

    /// <summary>
    /// الرقم الموحد للمنشأة
    /// </summary>
    public string UnionNumber { get; set; }

    /// <summary>
    /// اسم الجهة بالعربية
    /// </summary>
    public string NameAr { get; set; }

    /// <summary>
    /// اسم الجهة بالانجليزية
    /// </summary>
    public string NameEn { get; set; }

    /// <summary>
    ///  مصدر السجل التجاري
    /// </summary>
    public string? SourceCommercialName { get; set; }

    /// <summary>
    /// نوع النشاط التجاري بالانجليزية
    /// </summary>
    public string ActivityCommercialType { get; set; }

    /// <summary>
    /// نوع النشاط التجاري بالعربية
    /// </summary>
    public string ActivityCommercialTypeAr { get; set; }

    /// <summary>
    /// تاريخ بداية السجل
    /// </summary>
    public DateTime StartLicanceDate { get; set; }

    /// <summary>
    /// تاريخ التأكيد السنوي
    /// </summary>
    public DateTime AnnualConfirmationDate { get; set; }

    /// <summary>
    ///  رقم رخصة البلد
    /// </summary>
    public string? LicanceCountryNumber { get; set; }

    /// <summary>
    /// الاسم الترويجي للجهة
    /// </summary>
    public string? PublicName { get; set; }

    /// <summary>
    /// مرفق رخصة بلدي
    /// </summary>
    public string LicanceCountryAttachment { get; set; }

    /// <summary>
    ///  رقم رخصة السلامة
    /// </summary>
    public string SafetyLicenseNumber { get; set; }

    /// <summary>
    /// مرفق رخصة السلامة
    /// </summary>
    public string LicanceSafetyAttachment { get; set; }

    /// <summary>
    /// رقم المبني
    /// </summary>
    public string? BuildingNumber { get; set; }

    /// <summary>
    /// اسم الحي بالانجليزية
    /// </summary>
    public string RegionName { get; set; }

    /// <summary>
    /// اسم الحي بالعربي
    /// </summary>
    public string RegionNameAr { get; set; }

    /// <summary>
    /// الرقم البريدي
    /// </summary>
    public string? PostNumber { get; set; }

    /// <summary>
    /// اسم الشارع
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// الرقم الاضافي
    /// </summary>
    public string? AdditionalNumber { get; set; }

    /// <summary>
    ///  مساحة منطقة الاستقبال
    /// </summary>
    public double ReceptionArea { get; set; }

    /// <summary>
    /// عدد مواقف السيارات
    /// </summary>
    public double ParkingNumber { get; set; }

    /// <summary>
    /// المساحة الكلية للمرفق
    /// </summary>
    public double TotalArea { get; set; }

    /// <summary>
    /// نبذة تسويقية
    /// </summary>
    public string MarketingBio { get; set; }

    /// <summary>
    ///  بريد الكتروني الجهة
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// تأكيد البريد الالكتروني
    /// </summary>
    public bool IsEmailVerified { get; set; }

    /// <summary>
    /// رقم هاتف مدير الجهة
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// الموافقة علي القواعد والقوانين
    /// </summary>
    public bool RulesAcceptance { get; set; }

    public int FkCityId { get; set; }
}
