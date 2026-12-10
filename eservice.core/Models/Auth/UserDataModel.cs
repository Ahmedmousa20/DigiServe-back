namespace Core.Models.Auth;

/// <summary>
/// Display data of the signed-in user, carried by the user-data cookie and returned by
/// <c>GET api/externalAuth/me</c> so the SPA does not need to read the cookie from script.
/// </summary>
public class UserDataModel
{
    public string Version { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string FullNameAr { get; set; } = string.Empty;
    public string FullNameEn { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string RoleNameAr { get; set; } = string.Empty;
    public string ProfilePhoto { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int LinkedAccountId { get; set; }
    public int? CompanyId { get; set; }
    public int Pid { get; set; }
    public string UserId { get; set; } = string.Empty;
    public List<string> RoleIds { get; set; } = [];
    public List<string> Roles { get; set; } = [];
}
