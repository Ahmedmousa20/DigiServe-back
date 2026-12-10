using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using core.Extensions;
using infra.Utilities;
using Microsoft.AspNetCore.Http;

namespace infra.UserContext;

public sealed class UserContext : IUserContext
{
    private readonly CookiesPrefix _cookiePrefix;
    private readonly HttpContext _httpContext;

    public UserContext(IHttpContextAccessor httpContextAccessor, CookiesPrefix cookiePrefix)
    {
        _httpContext = httpContextAccessor.HttpContext;
        _cookiePrefix = cookiePrefix;
    }

    public (bool Exist, string Value) RemoteIp
    {
        get
        {
            var ip = _httpContext?.Connection.RemoteIpAddress.ToString();

            return (ip.HasValue(), ip);
        }
    }
    public (bool Exist, string Value) UserId
    {
        get
        {
            var userId = _httpContext.User.FindFirstValue("uid");
            return (Guid.TryParse(userId, out var uId), uId.ToString());
        }
    }
    public (bool Exist, IEnumerable<string> Value) RoleIds
    {
        get
        {
            var userRoles = new List<string>();

            var roles = _httpContext.User.FindAll(ClaimTypes.Role);

            if (roles is not null)
            {
                userRoles.AddRange(roles.Select(x => x.Value));
            }

            return (true, userRoles);
        }
    }
    public (bool, int Value) LinkedAccountId
    {
        get
        {
            var prefix = _cookiePrefix.GetCookiesPrefix();
            var accessToken = _httpContext.Request.Cookies[$"eservice_access_token_{prefix}"];
            if (string.IsNullOrEmpty(accessToken))
                return (false, 0);

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(accessToken);
                var linkedAccountClaim = jwt.Claims.FirstOrDefault(c => c.Type == "linkedAccountId")?.Value;

                return (int.TryParse(linkedAccountClaim, out var result), result);
            }
            catch
            {
                return (false, 0);
            }
        }
    }

    public (bool, int? Value) CompanyId
    {
        get
        {
            var prefix = _cookiePrefix.GetCookiesPrefix();

            var accessToken = _httpContext.Request.Cookies[$"eservice_access_token_{prefix}"];
            if (string.IsNullOrEmpty(accessToken))
                return (false, null);

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(accessToken);
                var companyClaim = jwt.Claims.FirstOrDefault(c => c.Type == "companyId")?.Value;
                if (companyClaim == "0")
                    return (false, null);
                if (int.TryParse(companyClaim, out var result))
                    return (true, result);
                return (false, null);
                //return (int.TryParse(companyClaim, out var result), result);
            }
            catch
            {
                return (false, null);
            }
        }
    }

    public (bool Exist, string Value) ApplicationType
    {
        get
        {
            var applicationType = _httpContext.User.FindFirstValue("applicationtype");
            return (applicationType.HasValue(), applicationType);
        }
    }

    public (bool, string Value) AccessToken
    {
        get
        {
            var prefix = _cookiePrefix.GetCookiesPrefix();
            var accessToken = _httpContext.Request.Cookies[$"eservice_access_token_{prefix}"];
            return (accessToken.HasValue(), accessToken);
        }
    }
    public (bool, string Value) RefreshToken
    {
        get
        {
            var prefix = _cookiePrefix.GetCookiesPrefix();
            var refreshToken = _httpContext.Request.Cookies[$"eservice_refresh_token_{prefix}"];
            return (refreshToken.HasValue(), refreshToken);
        }
    }
    public (bool, string Value) RefreshJti
    {
        get
        {
            var prefix = _cookiePrefix.GetCookiesPrefix();
            var refreshJti = _httpContext.Request.Cookies[$"eservice_refresh_jti_{prefix}"];
            return (refreshJti.HasValue(), refreshJti);
        }
    }

    public (bool Exist, int Value) ProfileId
    {
        get
        {
            var prefix = _cookiePrefix.GetCookiesPrefix();

            var accessToken = _httpContext.Request.Cookies[$"eservice_access_token_{prefix}"];
            if (string.IsNullOrEmpty(accessToken))
                return (false, 0);

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(accessToken);
                var profileClaim = jwt.Claims.FirstOrDefault(c => c.Type == "pid")?.Value;
                return (int.TryParse(profileClaim, out var result), result);
            }
            catch
            {
                return (false, 0);
            }
        }
        //get
        //{
        //    if (IsAuthenticated())
        //    {
        //        var profileId = _httpContext.User.FindFirstValue("pid");

        //        if (int.TryParse(profileId, out var pid))
        //            return (true, pid);

        //        return (false, default);
        //    }

        //    return (false, default);
        //}
    }

    public bool IsAuthenticated() => _httpContext?.User?.Identity != null;

    public bool IsHttpRequest() => _httpContext != null;

    public (bool Exist, IEnumerable<string> Value) RoleNames
    {
        get
        {
            if (!RoleIds.Exist)
                return (false, null);

            return (true, core.Models.SharedModels.RoleNames.GetRolNamesByIds(RoleIds.Value.ToList()));
        }
    }
}
