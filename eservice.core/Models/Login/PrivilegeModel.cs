using Core.Entities;

namespace Core.Models.Login;

public class PrivilegeModel : TransactionEntityBaseWithoutReleations
{
    public int? FkPrivilegeId { get; set; }
    public int? FkUserProfile { get; set; }
}
