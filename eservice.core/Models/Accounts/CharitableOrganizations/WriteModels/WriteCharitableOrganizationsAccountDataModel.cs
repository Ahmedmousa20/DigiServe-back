using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CharitableOrganizations.WriteModels;

public sealed class WriteCharitableOrganizationsAccountDataModel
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
