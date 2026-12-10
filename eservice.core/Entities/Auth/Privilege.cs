using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Setting;

namespace Core.Entities.Auth;

[Table("Privilege", Schema = "Login")]
public class Privilege : TransactionEntityBase
{
    public int? FkPrivilegeId { get; set; }

    [ForeignKey("FkPrivilegeId")]
    public EnumValue? PrivilegeToPage { get; set; }
    public int? FkUserProfile { get; set; }

    [ForeignKey("FkUserProfile")]
    public UserProfile UserProfile { get; set; }
}
