using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Extensions;

namespace core.Entities.Accounts.Comapanies;

[Table("Companies", Schema = nameof(Accounts))]
public sealed class Company : TransactionEntityBase
{
    /// <summary>
    ///  الرقم الموحد للمنشأة
    /// </summary>
    [StringLength(600)]
    public string UnionNumber { get; set; }

    /// <summary>
    /// نوع النشاط التجاري بالانجليزية
    /// </summary>
    [StringLength(600)]
    public string ActivityCommercialType { get; set; }

    /// <summary>
    /// نوع النشاط التجاري بالعربية
    /// </summary>
    [StringLength(600)]
    public string ActivityCommercialTypeAr { get; set; }

    /// <summary>
    ///  مصدر السجل التجاري
    /// </summary>
    [StringLength(600)]
    public string? SourceCommercialName { get; set; }

    /// <summary>
    ///  اسم الشركة باللغة الانجليزية
    /// </summary>
    [StringLength(600)]
    public string Name { get; set; }

    /// <summary>
    ///  اسم الشركة باللغة العربية
    /// </summary>
    [StringLength(600)]
    public string NameAr { get; set; }

    /// <summary>
    /// حالة السجل بالانجليزية
    /// </summary>
    [StringLength(600)]
    public string LicanceStatus { get; set; }

    /// <summary>
    /// حالة السجل بالعربية
    /// </summary>
    [StringLength(600)]
    public string LicanceStatusAr { get; set; }

    /// <summary>
    /// تاريخ بداية السجل
    /// </summary>
    [StringLength(600)]
    public DateTime StartLicanceDate { get; set; }

    /// <summary>
    /// تاريخ التأكيد السنوي
    /// </summary>
    public DateTime AnnualConfirmationDate { get; set; }

    /// <summary>
    ///  رقم الهاتف الشركة
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// نوع الشركة بالانجليزية
    /// </summary>
    [StringLength(600)]
    public string CompanyType { get; set; }

    /// <summary>
    /// نوع الشركة بالعربية
    /// </summary>
    [StringLength(600)]
    public string CompanyTypeAr { get; set; }

    /// <summary>
    /// اسم المالك
    /// </summary>
    [StringLength(600)]
    public string? OwnerName { get; set; }

    /// <summary>
    ///  الرقم الهوية
    /// </summary>
    [StringLength(600)]
    public string SSN { get; set; }

    /// <summary>
    /// الاسم الترويجي للشركة
    /// </summary>
    [StringLength(600)]
    public string? PublicName { get; set; }

    /// <summary>
    ///  رقم رخصة البلد
    /// </summary>
    [StringLength(600)]
    public string? LicanceCountryNumber { get; set; }

    /// <summary>
    /// رقم المبني
    /// </summary>
    [StringLength(600)]
    public string? BuildingNumber { get; set; }

    /// <summary>
    /// اسم الحي بالانجليزية
    /// </summary>
    [StringLength(600)]
    public string RegionName { get; set; }

    /// <summary>
    /// اسم الحي بالعربي
    /// </summary>
    [StringLength(600)]
    public string RegionNameAr { get; set; }

    /// <summary>
    /// الرقم البريدي
    /// </summary>
    [StringLength(600)]
    public string? PostNumber { get; set; }

    /// <summary>
    /// هل تم التحقق من رقم الهاتف
    /// </summary>
    public bool IsPhoneNumberVerified { get; set; }

    /// <summary>
    /// اسم الشارع
    /// </summary>
    [StringLength(600)]
    public string? Street { get; set; }

    /// <summary>
    ///  اسم المدينة بالانجليزية
    /// </summary>
    [StringLength(600)]
    public string City { get; set; }

    /// <summary>
    ///  اسم المدينة بالعربي
    /// </summary>
    [StringLength(600)]
    public string CityAr { get; set; }

    /// <summary>
    /// الرقم الاضافي
    /// </summary>
    [StringLength(600)]
    public string? AdditionalNumber { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    [StringLength(600)]
    public string? WebsiteUrl { get; set; }

    /// <summary>
    ///  البريد الالكتروني للشركة
    /// </summary>
    [StringLength(600)]
    public string Email { get; set; }

    /// <summary>
    /// تأكيد البريد الالكتروني
    /// </summary>
    public bool IsEmailVerified { get; set; }

    /// <summary>
    /// الموافقة علي القواعد والقوانين
    /// </summary>
    public bool RulesAcceptance { get; set; }

    /// <summary>
    /// الحساب المرتبط بالشركة
    /// </summary>
    public int LinkedAccountId { get; set; }

    public bool Finished() =>
        SourceCommercialName.HasValue()
        && PhoneNumber.HasValue()
        && OwnerName.HasValue()
        && PublicName.HasValue()
        && LicanceCountryNumber.HasValue()
        && BuildingNumber.HasValue()
        && PostNumber.HasValue()
        && Street.HasValue()
        && AdditionalNumber.HasValue()
        && WebsiteUrl.HasValue()
        && RulesAcceptance;
}
