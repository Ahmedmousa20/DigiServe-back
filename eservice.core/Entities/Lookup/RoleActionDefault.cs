using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("RoleActionDefault", Schema = "Lookup")]
public class RoleActionDefault : NotIdentityTransactionEntityBase
{
    public string FkRoleId { get; set; }
    public int FkDefaultActionId { get; set; }
}
