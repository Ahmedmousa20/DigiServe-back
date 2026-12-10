using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Admin.Lookup;
using core.Models.Orders;
using core.Models.Setting;
using Core.Models.Setting;

namespace core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;

public sealed class ReadCapabilitiesHeadquarterModel : IModelMarker
{

    public int Id { get; set; }
    /// <summary>
    /// الحساب المرتبط بالشركة
    /// </summary>
    public int FkLinkedAccountId { get; set; }

    /// <summary>
    /// ملكية المنشأة (Setting.EnumValue under EnumMain 17)
    /// </summary>
    public int? FkOwnershipId { get; set; }

    /// <summary>
    /// الرقم الموحد للمنشأة
    /// </summary>
    public string UnionNumber { get; set; }

    /// <summary>
    /// اسم المقر / نوع الحساب التجاري بالعربية
    /// </summary>
    public string NameAr { get; set; }

    /// <summary>
    /// اسم المقر / نوع الحساب التجاري بالانجليزية
    /// </summary>
    public string NameEn { get; set; }

    /// <summary>
    /// نوع النشاط التجاري
    /// </summary>
    public string CommercialActivityType { get; set; }

    /// <summary>
    /// مصدر السجل التجاري
    /// </summary>
    public string? SourceOfCommercialLicense { get; set; }

    /// <summary>
    ///  بالعربي اسم المدير التنفيذي
    /// </summary>
    public string CEONameAr { get; set; }

    /// <summary>
    ///  اسم المدير التنفيذي بالانجليزية
    /// </summary>
    public string CEONameEn { get; set; }

    /// <summary>
    /// رقم الهوية
    /// </summary>
    public string SSN { get; set; }

    /// <summary>
    /// تاريخ بداية التسجيل
    /// </summary>
    public DateTime IssueDate { get; set; }

    /// <summary>
    /// تاريخ نهاية التسجيل
    /// </summary>
    public DateTime DueDate { get; set; }

    /// <summary>
    /// الاسم الترويجي
    /// </summary>
    public string PromotionalName { get; set; }

    /// <summary>
    ///  نوع المقر المستضيف
    /// </summary>
    public int FKTypeId { get; set; }

    /// <summary>
    /// تصنيف المنشأة
    /// </summary>
    public int FKCategoryId { get; set; }

    /// <summary>
    /// التصنيف الفرعي
    /// </summary>
    public int FKSubCategoryId { get; set; }

    /// <summary>
    ///  المساحة الكلية للمنشأة
    /// </summary>
    public double TotalArea { get; set; }

    /// <summary>
    /// المساحة الكلية للاستقبال
    /// </summary>
    public double TotalReceptionArea { get; set; }

    /// <summary>
    ///  عدد مواقف السيارات
    /// </summary>
    public int NumberParkingSpaces { get; set; }

    /// <summary>
    /// نبذة تسويقية بالعربي
    /// </summary>
    public string BioAr { get; set; }

    /// <summary>
    /// نبذة تسويقية بالنجليزية
    /// </summary>
    public string BioEn { get; set; }

    /// <summary>
    ///  مرفق تسويقي
    /// </summary>
    public string? MarketingDocId { get; set; }

    /// <summary>
    ///  شهادة مرفق الملكية
    /// </summary>
    public string OwnershipCertificateDocId { get; set; }

    /// <summary>
    /// رقم رخصة بلدي
    /// </summary>
    public string MyCountryLicenseNumber { get; set; }

    /// <summary>
    /// مرفق رخصة بلدي
    /// </summary>
    public string MyCountryLicenseDocId { get; set; }

    /// <summary>
    /// رقم رخصة سلامة
    /// </summary>
    public string SafetyLicenseNumber { get; set; }

    /// <summary>
    /// مرفق  رخصة سلامة
    /// </summary>
    public string SafetyLicenseDocId { get; set; }

    /// <summary>
    ///  رقم رخصة السياحة
    /// </summary>
    public string TouristLicenseNumber { get; set; }

    /// <summary>
    /// مرفق رخصة السياحة
    /// </summary>
    public string TouristLicenseDocId { get; set; }

    /// <summary>
    /// تاريخ انتهاء رخصة السياحة
    /// </summary>
    public DateTime TourismDueDate { get; set; }

    /// <summary>
    /// المساحة الاجمالية للفندق
    /// </summary>
    public double TotalRantedArea { get; set; }

    /// <summary>
    /// عدد الغرف
    /// </summary>
    public int RoomsCount { get; set; }

    /// <summary>
    /// عدد النجوم
    /// </summary>
    public int StarsCount { get; set; }

    /// <summary>
    /// البريد الالكتروني للمنشأة
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// رقم هاتف المنشأة
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// رقم المبني
    /// </summary>
    public string BuildingNumber { get; set; }

    /// <summary>
    ///  الرمز البريدي
    /// </summary>
    public string PostalCode { get; set; }

    /// <summary>
    /// الحي
    /// </summary>
    public string Destrict { get; set; }

    /// <summary>
    /// الشارع
    /// </summary>
    public string Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public int FKCityId { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    public string SubNumber { get; set; }

    /// <summary>
    /// العنوان الفرعي
    /// </summary>
    public string ShortAddress { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// التعهد والموافقة بالشروط والاحكام
    /// </summary>
    public bool RulesAndConditionsAcceptance { get; set; }

    public EnumValueModel Type { get; set; }

    public EnumValueModel Category { get; set; }

    public SubEnumValueModel SubCategory { get; set; }
    public EnumValueModel? Ownership { get; set; }

    public LookupModel City { get; set; }
    public ICollection<ReadHallModel> Halls { get; set; } = new List<ReadHallModel>();

    public LinkedAccountModel LinkedAccount { get; set; }
}
