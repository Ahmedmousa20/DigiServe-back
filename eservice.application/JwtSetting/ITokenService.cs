using System.Security.Claims;
using Core.Models.Auth;
using Microsoft.AspNetCore.Http;

namespace Services.JwtSetting;

/// <summary>
/// End-to-end token and cookie management for the web app:
/// <b>access JWT</b>, <b>refresh JWT</b>, a lightweight <b>user-data JWT</b> for the frontend,
/// plus helpers to validate/refresh tokens and manage auth cookies.
/// </summary>
/// <remarks>
/// <para><b>Access token</b> includes user id, security stamp, and role claims. It is signed (RS256) and short-lived.</para>
/// <para><b>Refresh token</b> is a separate JWT carrying the same user id + the current security stamp and a <c>jti</c>.
/// It is validated server-side (ignoring lifetime) to rotate tokens safely and invalidate on password/role changes.</para>
/// <para><b>User-data token</b> is a read-only JWT with profile data used for UI rendering. Its cookie is HttpOnly
/// for portals listed in <c>AuthCookies:HttpOnlyUserDataPrefixes</c>; those SPAs read the same data from
/// <see cref="GetUserDataAsync"/> (<c>GET api/externalAuth/me</c>).</para>
/// </remarks>
public interface ITokenService
{
    /// <summary>
    /// Creates a short-lived <b>access token (JWT)</b> for the specified user.
    /// </summary>
    /// <param name="user">The Identity user.</param>
    /// <param name="applicationType">Optional marker claim for the client/application flavor.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Signed JWT string (RS256) suitable for the <c>Authorization: Bearer</c> header.</returns>
    public Task<string> CreateAccessTokenAsync(
        ApplicationUser user,
        string applicationType = "NONE",
        int linkedAccount = 0,
        int? companyId = 0,
        CancellationToken ct = default
    );

    /// <summary>
    /// Creates a lightweight <b>user-data token</b> (read by the frontend) that carries profile fields
    /// (names, phone, selected role labels, etc.). No sensitive data is included.
    /// </summary>
    /// <param name="user">The Identity user.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Signed JWT string stored in the user-data cookie.</returns>
    public Task<string> CreateUserDataTokenAsync(
        ApplicationUser user,
        int linkedAccount = 0,
        int companyId = 0,
        CancellationToken ct = default
    );

    /// <summary>
    /// Loads the display data of the user (the same values the user-data token carries).
    /// </summary>
    /// <param name="user">The Identity user.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<UserDataModel> GetUserDataAsync(ApplicationUser user, CancellationToken ct = default);

    /// <summary>
    /// Creates a <b>refresh token</b> JWT embedding the given <c>jti</c>, user id, and the user’s current <b>security stamp</b>.
    /// </summary>
    /// <param name="jti">A server-generated unique token id used to prevent replay.</param>
    /// <param name="user">The Identity user.</param>
    /// <returns>Signed refresh JWT string.</returns>
    public Task<string> CreateRefreshToken(
        string jti,
        ApplicationUser user,
        int currentLinkedAccountId = 0,
        int currentCompanyId = 0,
        CancellationToken ct = default
    );

    /// <summary>
    /// Validates the incoming refresh token (from cookies), enforces <b>stamp equality</b> and <b>jti</b> consistency,
    /// and if valid emits a fresh pair of access/refresh tokens plus a new user-data token, storing all into cookies.
    /// </summary>
    /// <returns>
    /// A result model indicating success or a specific error (missing token, invalid, expired by stamp mismatch, etc.).
    /// </returns>
    public Task<RefreshTokenResult> RefreshAsync();

    /// <summary>
    /// Writes all auth cookies (access, refresh, refresh-jti, user-data) with proper flags (Secure, SameSite from <c>AuthCookies:SameSite</c>, HttpOnly).
    /// </summary>
    /// <param name="accessToken">Access JWT.</param>
    /// <param name="refreshToken">Refresh JWT.</param>
    /// <param name="refreshJti">Refresh token <c>jti</c> stored separately for replay protection.</param>
    /// <param name="userDataToken">User-data JWT.</param>
    public void SetAuthCookies(string accessToken, string refreshToken, string refreshJti, string userDataToken);

    /// <summary>
    /// Extracts the principal from an expired (or near-expired) JWT, ignoring lifetime but verifying issuer, audience and signature.
    /// Useful for refresh workflows.
    /// </summary>
    /// <param name="token">A JWT string (typically the <i>refresh</i> token).</param>
    /// <returns>The claims principal if validation succeeds; otherwise <c>null</c>.</returns>
    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

    /// <summary>
    /// Reads auth tokens currently present in cookies (access, refresh, refresh-jti).
    /// </summary>
    /// <returns>A model of token values (may contain nulls if not present).</returns>
    public TokenCookieModel GetTokenFromCookies();

    /// <summary>
    /// Clears all auth cookies (access, refresh, refresh-jti, user-data) by writing expired cookies.
    /// </summary>
    /// <param name="context">Optional HTTP context; defaults to the current one.</param>
    public void ClearAuthCookies(HttpContext? context = null);
}
