using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;

public sealed class WriteProfessionalScientificHealthAssociationAccountDataModel
{
    /// <summary>
    /// رقم هاتف المنشأة
    /// </summary>
    [StringLength(250)]
    public string? Phone { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    public string? WebsiteUrl { get; set; }
}
