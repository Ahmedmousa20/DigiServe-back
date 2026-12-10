using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using services.Modules.Authentication.Queries.GetUserByAdSid;
using services.Modules.Authentication.Queries.GetUserByUpnOrSam;

namespace api.Auth;

/// <summary>
/// Maps Active Directory <b>group SIDs</b> into app <b>role</b> claims and optional <b>permission</b> claims,
/// but only after verifying that the Windows user is <b>provisioned in the DB</b>.
/// </summary>
/// <remarks>
/// <para><b>Provisioning gate:</b> A Windows-authenticated principal must exist in your application DB
/// (added by an admin) or they are treated as unauthenticated for authorization purposes.</para>
/// <para><b>Flow:</b> Extract SID/UPN/SAM → query DB (via MediatR) → if NOT found, return a new empty principal
/// (authorization will fail). If found, attach role/perm claims and a marker claim <c>provisioned=true</c>.</para>
/// <para><b>Mapping:</b> AD group SID → roles from <c>Auth:RoleMappings</c>, permissions from <c>Auth:PermissionMappings</c>.</para>
/// </remarks>
public sealed class AdGroupToRoleAndPermissionTransformer(IConfiguration cfg, IMediator mediator)
    : IClaimsTransformation
{
    #region Constants

    /// <summary>Claim type used by Windows identities to represent AD group SIDs.</summary>
    private const string GroupSidUri = "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";

    /// <summary>Primary SID (user/object SID) commonly present on Windows identities.</summary>
    private const string PrimarySidUri = ClaimTypes.PrimarySid;

    /// <summary>UPN claim type commonly used by Windows/AD.</summary>
    private const string UpnUri = ClaimTypes.Upn; // "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn"
    #endregion

    #region Configuration-backed maps

    /// <summary>AD Group SID → application role(s) (canonical role strings).</summary>
    private readonly Dictionary<string, string[]> _sidToRoles = cfg.GetSection("Auth:RoleMappings")
        .GetChildren()
        .ToDictionary(x => x.Key, x => x.Get<string[]>() ?? []);

    /// <summary>AD Group SID → application permission(s) (optional).</summary>
    private readonly Dictionary<string, string[]> _sidToPerms = cfg.GetSection("Auth:PermissionMappings")
        .GetChildren()
        .ToDictionary(x => x.Key, x => x.Get<string[]>() ?? []);

    #endregion

    #region IClaimsTransformation

    /// <summary>
    /// Ensures the Windows principal is provisioned in the DB, then enriches with role/permission claims.
    /// </summary>
    /// <param name="principal">The Windows (Negotiate) principal.</param>
    /// <returns>
    /// - If provisioned: the same principal plus an additional identity carrying role/perm claims and
    ///   a <c>provisioned=true</c> marker claim.<br/>
    /// - If NOT provisioned: a new, empty <see cref="ClaimsPrincipal"/> (unauthenticated), causing authorization to fail.
    /// </returns>
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        // 1) Extract identifiers from the Windows principal (SID, UPN, SAM/DOMAIN\user)
        var (sid, upn, sam) = ExtractIdentity(principal);

        // 2) Provisioning check via MediatR (DB lookup). Prefer SID when available.
        var provisioned = await IsProvisionedAsync(sid, upn, sam);
        if (!provisioned)
        {
            // HARD GATE: returning an empty principal means [Authorize] will reject the request.
            // This is the most reliable way to ensure "Windows user must also exist in DB".
            return new ClaimsPrincipal();
        }

        // 3) Build the app identity for roles/permissions (so RequireRole(...) matches ClaimTypes.Role)
        var appIdentity = new ClaimsIdentity(
            authenticationType: "AppRoleMapping",
            nameType: ClaimTypes.Name,
            roleType: ClaimTypes.Role
        );

        // Optional marker claim to make debugging/policies easy (you can require this in a policy if you like).
        appIdentity.AddClaim(new Claim("provisioned", "true"));

        // 4) Collect AD group SIDs from the Windows identity
        var groupSids = principal
            .Claims.Where(c => c.Type is GroupSidUri or ClaimTypes.GroupSid)
            .Select(c => c.Value)
            .Distinct()
            .ToList();

        // 5) Map group SIDs → roles & permissions
        foreach (var gsid in groupSids)
        {
            if (_sidToRoles.TryGetValue(gsid, out var roles))
            {
                foreach (var role in roles)
                {
                    // Avoid duplicates across identities
                    if (!principal.IsInRole(role))
                        appIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
                }
            }

            if (_sidToPerms.TryGetValue(gsid, out var perms))
            {
                foreach (var p in perms)
                {
                    if (!principal.HasClaim("perm", p))
                        appIdentity.AddClaim(new Claim("perm", p));
                }
            }
        }

        // 6) Attach only if we actually added something (or keep marker regardless; up to you)
        if (appIdentity.Claims.Any())
            principal.AddIdentity(appIdentity);

        return principal;
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Extracts (SID, UPN, SAM/DOMAIN\user) from the Windows principal.
    /// </summary>
    private static (string? sid, string? upn, string? sam) ExtractIdentity(ClaimsPrincipal principal)
    {
        string? sid = principal.FindFirstValue(PrimarySidUri);

        // UPN claim if present (normalize lower)
        string? upn = principal.FindFirstValue(UpnUri);
        if (!string.IsNullOrWhiteSpace(upn))
            upn = upn.Trim().ToLowerInvariant();

        // SAM appears in IIdentity.Name as DOMAIN\user for Windows principals
        string? sam = principal.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(sam))
            sam = sam.Trim(); // keep original case; repo will normalize for compare

        return (sid, upn, sam);
    }

    /// <summary>
    /// Queries the DB to verify the Windows user exists (is provisioned & active).
    /// </summary>
    private async Task<bool> IsProvisionedAsync(string? sid, string? upn, string? sam)
    {
        // If you have a GetUserByAdSidQuery, prefer it (more stable than names)
        if (!string.IsNullOrWhiteSpace(sid))
        {
            var bySid = await mediator.Send(new GetUserByAdSidQuery(sid));
            if (bySid is not null)
                return true;
        }

        // Fall back to UPN or SAM via your existing query
        if (!string.IsNullOrWhiteSpace(upn))
        {
            var res = await mediator.Send(new GetUserByUpnOrSamQuery(upn));
            if (res is not null)
                return true;
        }

        if (!string.IsNullOrWhiteSpace(sam))
        {
            var res = await mediator.Send(new GetUserByUpnOrSamQuery(sam));
            if (res is not null)
                return true;
        }

        return false;
    }

    #endregion
}
