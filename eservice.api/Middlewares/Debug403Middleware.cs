using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace MiddleWares
{
    public class Debug403Middleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"➡️ Debug403Middleware started for path: {context.Request.Path}");

            // نسمح للطلب يكمل ونشوف النتيجة
            await _next(context);

            // لو النتيجة 403 أو 401، نطبع السبب
            if (context.Response.StatusCode == 403 || context.Response.StatusCode == 401)
            {
                Console.WriteLine("⚠️ Forbidden/Unauthorized Request");
                Console.WriteLine($"Path: {context.Request.Path}");
                Console.WriteLine($"Status: {context.Response.StatusCode}");

                // عرض كل الـ Schemes اللي اتسجلت
                var auth = context.RequestServices.GetRequiredService<IAuthenticationSchemeProvider>();
                var schemes = await auth.GetAllSchemesAsync();
                Console.WriteLine($"Available Schemes: {string.Join(", ", schemes.Select(s => s.Name))}");

                // عرض كل الـ Claims لو المستخدم متحقق
                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    Console.WriteLine("✅ Authenticated user:");
                    foreach (Claim c in context.User.Claims)
                    {
                        Console.WriteLine($"   {c.Type} = {c.Value}");
                    }
                }
                else
                {
                    Console.WriteLine("❌ User not authenticated.");
                }
            }
        }
    }

    public static class Debug403MiddlewareExtensions
    {
        public static IApplicationBuilder UseDebug403(this IApplicationBuilder app) =>
            app.UseMiddleware<Debug403Middleware>();
    }
}
