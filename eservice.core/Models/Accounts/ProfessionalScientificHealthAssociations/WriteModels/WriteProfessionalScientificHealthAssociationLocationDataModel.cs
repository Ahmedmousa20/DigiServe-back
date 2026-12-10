using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;

public sealed class WriteProfessionalScientificHealthAssociationLocationDataModel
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
    public string? District { get; set; }

    /// <summary>
    /// الشارع
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    public string? SubNumber { get; set; }

    /// <summary>
    /// العنوان الفرعي
    /// </summary>
    public string? ShortAddress { get; set; }
}
