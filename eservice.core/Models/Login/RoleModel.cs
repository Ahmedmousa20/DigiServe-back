using Core.Entities;

namespace Core.Models.Login;

public class RoleModel : TransactionEntityBaseWithoutReleations
{
    public string Id { get; set; }
    public string RoleName { get; set; }
    public string RoleNameAr { get; set; }
    public string Name { get; set; }
}
