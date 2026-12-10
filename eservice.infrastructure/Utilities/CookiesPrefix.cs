using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace infra.Utilities
{
    public class CookiesPrefix
    {
        private readonly IHttpContextAccessor _http;
        private readonly IConfiguration _config;

        public CookiesPrefix(IHttpContextAccessor http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public string GetCookiesPrefix()
        {
            var ctx = _http.HttpContext;

            if (ctx == null)
                return "ext";

            var origin = ctx.Request.Headers["Origin"].ToString().ToLower();
            var referer = ctx.Request.Headers["Referer"].ToString().ToLower();

            var externalOrigin = _config["CookiesPrefix:ExternalOrigin"]?.ToLower();
            var internalOrigin1 = _config["CookiesPrefix:InternalOrigin1"]?.ToLower();
            var internalOrigin2 = _config["CookiesPrefix:InternalOrigin2"]?.ToLower();
            var externalPort = _config["CookiesPrefix:ExternalPort"];
            var internalPort = _config["CookiesPrefix:InternalPort"];

            // external
            if (!string.IsNullOrEmpty(externalOrigin) &&
                (origin.Contains(externalOrigin) || referer.Contains(externalOrigin)))
            {
                return "ext";
            }
            // external
            if (!string.IsNullOrEmpty(externalPort) && origin.Contains($":{externalPort}"))
            {
                return "ext";
            }
            // internal
            if (!string.IsNullOrEmpty(internalOrigin1) &&
                (origin.Contains(internalOrigin1) || referer.Contains(internalOrigin1)))
            {
                return "int";
            }
            if (!string.IsNullOrEmpty(internalOrigin2) &&
                (origin.Contains(internalOrigin2) || referer.Contains(internalOrigin2)))
            {
                return "int";
            }
            if (!string.IsNullOrEmpty(internalPort) && origin.Contains($":{internalPort}"))
            {
                return "int";
            }
            return "ext";
        }
    }
}
