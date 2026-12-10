using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public class WriteCapabilitiesHeadquarterVerifyDataModel
{


    /// <summary>
    /// البريد الالكتروني للمنشأة
    /// </summary>
    [StringLength(250)]
    public string? Email { get; set; }

}
