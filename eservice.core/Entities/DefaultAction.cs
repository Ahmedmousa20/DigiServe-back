using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Lookup;

namespace Core.Entities;

[Table("DefaultAction", Schema = "Lookup")]
public class DefaultAction : NotIdentityTransactionEntityBase
{
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string Hint { get; set; }
    public bool? IsActive { get; set; }

    [ForeignKey("FkDefaultActionId")]
    public ICollection<ProfileDefaultAction>? ProfileDefaultActions { get; set; }

    [ForeignKey("FkDefaultActionId")]
    public ICollection<RoleActionDefault>? RoleActionDefaults { get; set; }
}
