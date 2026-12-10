using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public sealed class WriteCapabilitiesHeadquarterAccountDataModel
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
