namespace core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;

/// <summary>
/// بيانات الحساب (الهيدر) وبيانات المقر
/// </summary>
public sealed class ReadCapabilitiesHeadquarterAccountDetailsModel : IModelMarker
{
    /// <summary>
    /// بيانات الحساب - بيانات مدير الحساب
    /// </summary>
    public CapabilitiesHeadquarterHeaderDataModel HeaderData { get; set; }

    /// <summary>
    /// بيانات المقر
    /// </summary>
    public CapabilitiesHeadquarterMainDataModel MainData { get; set; }
}
