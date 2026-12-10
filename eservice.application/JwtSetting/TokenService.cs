using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Core.Entities.Auth;
using Core.Exceptions;
using Core.Models.Auth;
using infra.UserContext;
using infra.Utilities;
using Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.Certificates;
using Services.Error;

namespace Services.JwtSetting;

/// <summary>
/// Default implementation of <see cref="ITokenService"/>.
/// </summary>
public sealed class TokenService(
    IOptions<JWT> jwtOptions,
    UserManager<ApplicationUser> userManager,
    ApplicationDBContext db,
    IHttpContextAccessor httpContextAccessor,
    IUserContext userContext,
    IWebHostEnvironment webHostEnvironment,
    IConfiguration config,
    CookiesPrefix cookiesPrefix
) : ITokenService
{
    /// <summary>
    /// Response header set whenever the auth cookies are (re)issued. It must be listed in the CORS
    /// exposed headers so cross-origin SPAs can read it.
    /// </summary>
    public const string SessionRefreshedHeader = "X-Session-Refreshed";

    #region Fields

    private readonly JWT _jwt = jwtOptions.Value;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ApplicationDBContext _db = db;
    private readonly IHttpContextAccessor _http = httpContextAccessor;
    private readonly IUserContext _userContext = userContext;
    private readonly SigningAudienceCertificate _signing = new SigningAudienceCertificate(webHostEnvironment);
    private readonly string? _cookieDomain = config["DOMAIN:Parent"];
    private readonly string? _cookieExternalDomain = config["DOMAIN:External"];
    private readonly string? _cookieInernalDomain = config["DOMAIN:Internal"];

    // Every portal reaches the API from the same site (same origin through the IIS reverse proxy in
    // production, localhost in development), so Lax is enough and blocks cross-site use of the cookies.
    private readonly SameSiteMode _cookieSameSite = config.GetValue("AuthCookies:SameSite", SameSiteMode.Lax);

    // Cookie prefixes whose SPA loads the user from GET api/externalAuth/me, so their user-data cookie
    // is HttpOnly like the token cookies. The internal portal ("int") still reads it via document.cookie.
    private readonly string[] _httpOnlyUserDataPrefixes =
        config.GetSection("AuthCookies:HttpOnlyUserDataPrefixes").Get<string[]>() ?? ["ext"];

    #endregion

    #region ITokenService — Access token

    /// <inheritdoc />
    public async Task<string> CreateAccessTokenAsync(
        ApplicationUser user,
        string applicationType = "NONE",
        int linkedAccount = 0,
        int? companyId = 0,
        CancellationToken ct = default
    )
    {
        ArgumentNullException.ThrowIfNull(user);

        // Identity claims (user claims) + role claims
        IList<Claim> userClaims = await _userManager.GetClaimsAsync(user);
        List<string> roleIds = await GetRoleIdsAsync(user.Id, ct);
        List<string> roleNames = await GetRoleNamesAsync(user.Id, ct);
        UserProfile profile = await _db.UserProfile.AsNoTracking().FirstOrDefaultAsync(p => p.FkUserId == user.Id, ct);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("uid", user.Id),
            new("pid", profile?.Id.ToString() ?? "0"),
            new("stamp", user.SecurityStamp ?? Guid.NewGuid().ToString()),
            new("applicationtype", applicationType),
            new("linkedAccountId", linkedAccount.ToString()),
            new("companyId", companyId.ToString()),
        };

        claims.AddRange(userClaims);
        claims.AddRange(roleIds.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(roleNames.Select(r => new Claim("roles", r)));

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(config.GetValue<int>("JWT:AccessTokenExpirationMinutes")),
            signingCredentials: _signing.GetAudienceSigningKey()
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    #endregion

    #region ITokenService — User data token

    /// <inheritdoc />
    public async Task<string> CreateUserDataTokenAsync(
        ApplicationUser user,
        int linkedAccount = 0,
        int companyId = 0,
        CancellationToken ct = default
    )
    {
        UserDataModel userData = await GetUserDataAsync(user, ct);

        var claims = new List<Claim>
        {
            new("version", userData.Version),
            new("isActive", userData.IsActive.ToString()),
            new("fullNameAr", userData.FullNameAr),
            new("fullNameEn", userData.FullNameEn),
            new("roleId", userData.RoleId),
            new("roleName", userData.RoleName),
            new("roleNameAr", userData.RoleNameAr),
            new("profilePhoto", userData.ProfilePhoto),
            new("phoneNumber", userData.PhoneNumber),
            new("email", userData.Email),
            new("linkedAccountId", userData.LinkedAccountId.ToString()),
            new("companyId", userData.CompanyId.ToString()),
            new("pid", userData.Pid.ToString()),
            new("userId", userData.UserId),
        };

        claims.AddRange(userData.RoleIds.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(userData.Roles.Select(r => new Claim("roles", r)));

        var token = new JwtSecurityToken(
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(config.GetValue<int>("JWT:AccessTokenExpirationMinutes")),
            signingCredentials: _signing.GetAudienceSigningKey()
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <inheritdoc />
    public async Task<UserDataModel> GetUserDataAsync(ApplicationUser user, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        UserProfile profile = await _db.UserProfile.AsNoTracking().FirstOrDefaultAsync(p => p.FkUserId == user.Id, ct);
        UserAuditing? auditing = await _db
            .UserAuditings.AsNoTracking()
            .FirstOrDefaultAsync(a => a.UserId == user.Id, ct);

        // Optional: resolve a primary role label (from auditing) for convenience
        var roleId = auditing?.RoleId ?? string.Empty;
        ApplicationRole? roleObj = string.IsNullOrWhiteSpace(roleId)
            ? null
            : await _db.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roleId, ct);

        return new UserDataModel
        {
            Version = auditing?.UserUpdateVersion ?? string.Empty,
            IsActive = user.IsActive,
            FullNameAr = profile?.FullNameAr ?? string.Empty,
            FullNameEn = profile?.FullNameEn ?? string.Empty,
            RoleId = roleId,
            RoleName = roleObj?.RoleName ?? string.Empty,
            RoleNameAr = roleObj?.RoleNameAr ?? string.Empty,
            ProfilePhoto = profile?.ProfilePhoto ?? string.Empty,
            PhoneNumber = profile?.PhoneNumber ?? string.Empty,
            Email = user.Email ?? string.Empty,
            LinkedAccountId = _userContext.LinkedAccountId.Value,
            CompanyId = _userContext.CompanyId.Value,
            Pid = profile?.Id ?? 0,
            UserId = user.Id.ToLower(),
            RoleIds = await GetRoleIdsAsync(user.Id, ct),
            Roles = await GetRoleNamesAsync(user.Id, ct),
        };
    }

    #endregion

    #region ITokenService — Refresh token (create & rotate)

    /// <inheritdoc />
    public async Task<string> CreateRefreshToken(
        string jti,
        ApplicationUser user,
        int currentLinkedAccountId = 0,
        int currentCompanyId = 0,
        CancellationToken ct = default
    )
    {
        var linkedAccountId = _userContext.LinkedAccountId.Value;
        var companyId = _userContext.CompanyId.Value;

        ArgumentException.ThrowIfNullOrEmpty(jti);
        ArgumentNullException.ThrowIfNull(user);

        var stamp = user.SecurityStamp ?? Guid.NewGuid().ToString();
        UserProfile profile = await _db.UserProfile.AsNoTracking().FirstOrDefaultAsync(p => p.FkUserId == user.Id, ct);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, jti),
            new("uid", user.Id),
            new("stamp", stamp),
            new("pid", profile?.Id.ToString() ?? "0"),
            new("linkedAccountId", linkedAccountId.ToString()),
            new("companyId", companyId.ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(config.GetValue<int>("JWT:RefreshTokenExpirationMinutes")),
            signingCredentials: _signing.GetAudienceSigningKey()
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <inheritdoc />
    public async Task<RefreshTokenResult> RefreshAsync()
    {
        try
        {
            TokenCookieModel? cookies = GetTokenFromCookies();
            var refreshToken = cookies?.RefreshToken;
            var cookieJti = cookies?.RefreshJti;
            var linkedAccountId = _userContext.LinkedAccountId.Value;
            var compId = _userContext.CompanyId.Value;
            if (string.IsNullOrWhiteSpace(refreshToken) || string.IsNullOrWhiteSpace(cookieJti))
            {
                return new RefreshTokenResult
                {
                    Success = false,
                    ErrorMessageKey = ErrorMessages.NoRefreshTokenFound,
                    ErrorMessage = "No refresh token found",
                };
            }

            ClaimsPrincipal? principal = GetPrincipalFromExpiredToken(refreshToken);
            if (principal is null)
            {
                return new RefreshTokenResult
                {
                    Success = false,
                    ErrorMessageKey = ErrorMessages.InvalidRefreshToken,
                    ErrorMessage = "Invalid refresh token",
                };
            }

            // Enforce jti replay protection (cookie jti must equal token jti)
            var tokenJti = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if (!string.Equals(tokenJti, cookieJti, StringComparison.Ordinal))
            {
                return new RefreshTokenResult
                {
                    Success = false,
                    ErrorMessageKey = ErrorMessages.InvalidRefreshToken,
                    ErrorMessage = "Refresh token replay detected",
                };
            }

            var userId = principal.FindFirstValue("uid");
            var tokenStamp = principal.FindFirstValue("stamp");
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(tokenStamp))
            {
                return new RefreshTokenResult
                {
                    Success = false,
                    ErrorMessageKey = ErrorMessages.InvalidRefreshToken,
                    ErrorMessage = "Missing uid/stamp claims",
                };
            }

            ApplicationUser? user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return new RefreshTokenResult
                {
                    Success = false,
                    ErrorMessageKey = ErrorMessages.InvalidRefreshToken,
                    ErrorMessage = "User not found",
                };
            }

            // Critical: stamp must match the CURRENT security stamp to be valid
            var currentStamp = user.SecurityStamp ?? string.Empty;
            if (!string.Equals(tokenStamp, currentStamp, StringComparison.Ordinal))
            {
                return new RefreshTokenResult
                {
                    Success = false,
                    ErrorMessageKey = ErrorMessages.RefreshTokenExpired,
                    ErrorMessage = "Refresh token invalidated by security stamp change",
                };
            }

            // Rotate
            var newJti = Guid.NewGuid().ToString();
            var newRefresh = await CreateRefreshToken(newJti, user);
            var newAccess = await CreateAccessTokenAsync(user, linkedAccount: linkedAccountId, companyId: compId);
            var newUserData = await CreateUserDataTokenAsync(user);

            SetAuthCookies(newAccess, newRefresh, newJti, newUserData);

            return new RefreshTokenResult { Success = true, NewAccessToken = newAccess };
        }
        catch (Exception ex)
        {
            // Wrap as a known external error (avoid leaking internals)
            throw new ExternalServiceException(ErrorMessages.Auth_ExternalError, ex);
        }
    }

    #endregion

    #region ITokenService — Cookies & validation

    /// <inheritdoc />
    public void SetAuthCookies(string accessToken, string refreshToken, string refreshJti, string userDataToken)
    {
        HttpContext? ctx = _http.HttpContext;
        if (ctx is null)
            return;

        var prefix = cookiesPrefix.GetCookiesPrefix();
        string domain = prefix switch
        {
            "ext" => _cookieExternalDomain,
            "int" => _cookieInernalDomain,
            _ => _cookieDomain,
        };
        // Align cookie lifetimes with refresh token to keep UX predictable
        DateTimeOffset expires = DateTimeOffset.UtcNow.AddMinutes(
            config.GetValue<int>("JWT:RefreshTokenExpirationMinutes")
        );

        CookieOptions MakeOptions(bool httpOnly)
        {
            return new CookieOptions
            {
                HttpOnly = httpOnly,
                Secure = true,
                Path = "/",
                SameSite = _cookieSameSite,
                Expires = expires,
                Domain = domain, // null => host-only cookie
            };
        }

        CookieOptions httpOnly = MakeOptions(httpOnly: true);
        CookieOptions userData = MakeOptions(
            httpOnly: _httpOnlyUserDataPrefixes.Contains(prefix, StringComparer.OrdinalIgnoreCase)
        );

        ctx.Response.Cookies.Append($"eservice_access_token_{prefix}", accessToken, httpOnly);
        ctx.Response.Cookies.Append($"eservice_refresh_token_{prefix}", refreshToken, httpOnly);
        ctx.Response.Cookies.Append($"eservice_refresh_jti_{prefix}", refreshJti, httpOnly);
        ctx.Response.Cookies.Append($"eservice_user_data_{prefix}", userDataToken, userData);

        // The SPA cannot see HttpOnly cookies change, so tell it to reload the user (api/externalAuth/me).
        ctx.Response.Headers[SessionRefreshedHeader] = "true";
    }

    /// <inheritdoc />
    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = _jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signing.GetAudienceSigningKey().Key,
            ValidateLifetime = false, // ignore exp for refresh flow
        };

        var handler = new JwtSecurityTokenHandler();
        try
        {
            ClaimsPrincipal principal = handler.ValidateToken(token, parameters, out SecurityToken? secToken);
            return
                secToken is not JwtSecurityToken jwt
                || !string.Equals(jwt.Header.Alg, SecurityAlgorithms.RsaSha256, StringComparison.OrdinalIgnoreCase)
                ? throw new SecurityTokenException("Invalid token algorithm")
                : principal;
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public TokenCookieModel GetTokenFromCookies()
    {
        return new TokenCookieModel
        {
            AccessToken = _userContext.AccessToken.Value,
            RefreshToken = _userContext.RefreshToken.Value,
            RefreshJti = _userContext.RefreshJti.Value,
        };
    }

    /// <inheritdoc />
    public void ClearAuthCookies(HttpContext? context = null)
    {
        context ??= _http.HttpContext;
        if (context is null)
            return;
        var prefix = cookiesPrefix.GetCookiesPrefix();
        string domain = prefix switch
        {
            "ext" => _cookieExternalDomain,
            "int" => _cookieInernalDomain,
            _ => _cookieDomain,
        };
        var expired = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            Path = "/",
            SameSite = _cookieSameSite,
            Expires = DateTime.UtcNow.AddMinutes(-1),
            Domain = domain,
        };

        context.Response.Cookies.Append($"eservice_access_token_{prefix}", "", expired);
        context.Response.Cookies.Append($"eservice_refresh_token_{prefix}", "", expired);
        context.Response.Cookies.Append($"eservice_refresh_jti_{prefix}", "", expired);
        context.Response.Cookies.Append($"eservice_user_data_{prefix}", "", expired);
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Loads role names for the user via the AspNetUserRoles/AspNetRoles tables.
    /// </summary>
    private async Task<List<string>> GetRoleIdsAsync(string userId, CancellationToken ct)
    {
        List<string> roleIds = await _db
            .UserRoles.Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync(ct);

        return roleIds.Count == 0
            ? []
            : await _db.Roles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Id).ToListAsync(ct);
    }

    private async Task<List<string>> GetRoleNamesAsync(string userId, CancellationToken ct)
    {
        List<string> roleIds = await _db
            .UserRoles.Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync(ct);

        return roleIds.Count == 0
            ? []
            : await _db.Roles.Where(r => roleIds.Contains(r.Id)).Select(r => r.RoleName).ToListAsync(ct);
    }

    #endregion
}
