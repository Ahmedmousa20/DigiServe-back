namespace core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;

/// <summary>
/// بيانات المقر
/// </summary>
public sealed class CapabilitiesHeadquarterMainDataModel
{
    /// <summary>
    /// العنوان الوطني المختصر - لا يوجد مصدر له حاليا
    /// </summary>
    public string? ShortAddress { get; set; }

    /// <summary>
    /// المدينة بالعربية
    /// </summary>
    public string? CityNameAr { get; set; }

    /// <summary>
    /// المدينة بالانجليزية
    /// </summary>
    public string? CityNameEn { get; set; }

    /// <summary>
    /// الحي
    /// </summary>
    public string? District { get; set; }

    /// <summary>
    /// الشارع
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// رقم المبنى
    /// </summary>
    public string? BuildingNumber { get; set; }

    /// <summary>
    /// الرمز البريدي
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// رقم رخصة السياحة
    /// </summary>
    public string? TouristLicenseNumber { get; set; }
}
