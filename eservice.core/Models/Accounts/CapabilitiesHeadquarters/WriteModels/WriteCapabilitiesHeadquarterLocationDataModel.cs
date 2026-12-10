using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public sealed class WriteCapabilitiesHeadquarterLocationDataModel
{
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
    public string? Destrict { get; set; }

    /// <summary>
    /// الشارع
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public int FKCityId { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    public string? SubNumber { get; set; }

    /// <summary>
    /// العنوان الفرعي
    /// </summary>
    public string? ShortAddress { get; set; }
}
