using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class RoleActionDefaultModel : TransactionEntityBaseWithoutReleations
{
    public string FkRoleId { get; set; }
    public int FkDefaultActionId { get; set; }
}
