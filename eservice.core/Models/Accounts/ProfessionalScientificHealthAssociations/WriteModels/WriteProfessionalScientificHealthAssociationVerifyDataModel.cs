using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;

public class WriteProfessionalScientificHealthAssociationVerifyDataModel
{
    /// <summary>
    /// البريد الالكتروني للمنشأة
    /// </summary>
    [StringLength(250)]
    public string? Email { get; set; }
}
