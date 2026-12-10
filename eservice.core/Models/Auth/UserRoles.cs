using System.ComponentModel.DataAnnotations.Schema;
using Core.Models.Auth;
using Microsoft.AspNetCore.Identity;

namespace core.Models.Auth;

[Table("AspNetUserRoles")]
public class ApplicationUserRole : IdentityUserRole<string>, IEntityMarker
{
    // Navigation properties (optional)
    public virtual ApplicationUser User { get; set; }
    public virtual ApplicationRole Role { get; set; }
}
