using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CharitableOrganizations.WriteModels;

public class WriteCharitableOrganizationsVerifyDataModel
{
    /// <summary>
    /// البريد الالكتروني للمنشأة
    /// </summary>
    [StringLength(250)]
    public string? Email { get; set; }
}
