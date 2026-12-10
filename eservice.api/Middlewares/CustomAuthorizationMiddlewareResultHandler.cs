using Microsoft.AspNetCore.Authorization.Policy;
using Services.Error;

public class CustomAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult
    )
    {
        if (authorizeResult.Forbidden)
        {
            var response = ApiResponse<object>.Fail(
                ErrorMessages.ForbiddenAccess,
                ErrorMessages.GetDefaultMessage(ErrorMessages.ForbiddenAccess)
            );
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(response);
            return;
        }

        if (authorizeResult.Challenged)
        {
            var response = ApiResponse<object>.Fail(
                ErrorMessages.Auth_AccessDenied,
                "Authentication is required to access this resource."
            );
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(response);
            return;
        }

        // Otherwise, let default handler proceed
        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}
