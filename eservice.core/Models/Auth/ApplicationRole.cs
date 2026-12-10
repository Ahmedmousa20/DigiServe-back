using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Lookup;
using Microsoft.AspNetCore.Identity;

namespace Core.Models.Auth;

[Table(nameof(ApplicationRole))]
public class ApplicationRole : IdentityRole<string>, IEntityMarker
{
    [MaxLength(250)]
    public string? RoleName { get; set; }
    public string? RoleNameAr { get; set; }
    public int? RoleKey { get; set; }
    public bool? IsActive { get; set; }
    public string? LastUpdateUserId { get; set; }
    public DateTime? LastUpdateDate { get; set; }

    [ForeignKey("FkRoleId")]
    public ICollection<RoleActionDefault>? RoleActionDefaults { get; set; }
}
