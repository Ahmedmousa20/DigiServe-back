using Core.Models.Auth;

namespace Core.Entities.Auth;

public class UserAuditing
{
    public int AuditId { get; set; }
    public string UserId { get; set; }

    // Audit Info
    public int? CreationUserId { get; set; }
    public string RoleId { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public string UserUpdateVersion { get; set; }

    public ApplicationUser User { get; set; }
}
