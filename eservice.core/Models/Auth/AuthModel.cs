using core.Models.Auth;
using core.Models.Orders;
using Core.Entities.Auth;

namespace Core.Models.Auth;

public class AuthModel
{
    public int? Id { get; set; }
    public string? Message { get; set; }
    public int? MessageCode { get; set; }
    public bool IsAuthenticated { get; set; } = false;
    public bool? IsPhoneVerified { get; set; }
    public bool? IsEmailVerified { get; set; }
    public string? token { get; set; }
    public string? Email { get; set; }
    public DateTime ExpireOn { get; set; }
    public string? RoleId { get; set; }
    public string? RoleName { get; set; }
    public string? RoleNameAr { get; set; }
    public string? FullName { get; set; }
    public string? FullNameAr { get; set; }
    public string? ProfilePhoto { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public List<Privilege>? Privileges { get; set; }
    public List<AuthRole> Roles { get; set; } = new List<AuthRole>();

    public LinkedAccountModel? CurrentLinkedAccount { get; set; }
    public List<LinkedAccountModel>? LinkedAccounts { get; set; } = new();
}
