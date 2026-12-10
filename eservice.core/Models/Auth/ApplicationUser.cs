using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;
using core.Entities.Auth;
using Core.Entities.Auth;
using Microsoft.AspNetCore.Identity;
using static core.Enum.Enum;

namespace Core.Models.Auth;

[Table(nameof(ApplicationUser))]
public class ApplicationUser : IdentityUser<string>, IEntityMarker
{
    public override string? PasswordHash { get; set; }

    #region Windows / Active Directory identifiers (used by the provisioning gate)

    /// <summary>
    /// The user’s **Active Directory Security Identifier (SID)** (preferred, stable identifier).
    /// </summary>
    /// <remarks>
    /// <para>
    /// When a Windows identity authenticates via Negotiate, ASP.NET places SID claims (e.g.
    /// <see cref="ClaimTypes.PrimarySid"/>). Matching by SID is most robust because it survives username/UPN renames.
    /// </para>
    /// <para>Example: <c>S-1-5-21-123456789-234567890-345678901-1234</c></para>
    /// <para><b>Indexing:</b> add a nonclustered index on this column; consider uniqueness per directory.</para>
    /// </remarks>
    public string? AdSid { get; set; }

    /// <summary>
    /// The user’s **User Principal Name (UPN)** as exposed by the directory.
    /// </summary>
    /// <remarks>
    /// <para>Example: <c>jane.doe@corp.local</c></para>
    /// <para>
    /// Used as a fallback match when SID is not available on the principal. UPNs can change (rename/migration),
    /// so favor <see cref="AdSid"/> where possible.
    /// </para>
    /// </remarks>
    public string? Upn { get; set; }

    /// <summary>
    /// The user’s **SAM account name** (DOMAIN\username) or equivalent NetBIOS-style name.
    /// </summary>
    /// <remarks>
    /// <para>Example: <c>CORP\jane.doe</c></para>
    /// <para>
    /// Matching fallback when only <see cref="IdentityUser{TKey}.UserName"/> or <see cref="System.Security.Principal.IIdentity.Name"/>
    /// is present in the principal. Like UPN, this may change; prefer <see cref="AdSid"/>.
    /// </para>
    /// </remarks>
    public string? SamAccountName { get; set; }

    #endregion

    public UserProfile? Profile { get; set; }
    public UserAuditing? Auditing { get; set; }
    public UserSecurity? Security { get; set; }
    public InternalUserProfile InternalUserProfile { get; set; }
    public bool IsActive { get; set; }
    public AuthenticationProvider AuthenticationProvider { get; set; }

    // Navigation collections
    public ICollection<UserLoginHistory> LoginHistories { get; set; } = new List<UserLoginHistory>();
    public ICollection<UserOtpHistory> OtpHistories { get; set; } = new List<UserOtpHistory>();
}
