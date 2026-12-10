namespace core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;

/// <summary>
/// بيانات الحساب - تُملأ من AspNetUserProfiles
/// </summary>
public sealed class CapabilitiesHeadquarterHeaderDataModel
{
    /// <summary>
    /// اسم مدير الحساب
    /// </summary>
    public string? NameAr { get; set; }

    /// <summary>
    /// الاسم بالانجليزية
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// رقم الهوية
    /// </summary>
    public string? NationalId { get; set; }

    /// <summary>
    /// هاتف مدير الحساب
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// البريد الالكتروني لمدير الحساب
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    public string? WebsiteUrl { get; set; }
}
