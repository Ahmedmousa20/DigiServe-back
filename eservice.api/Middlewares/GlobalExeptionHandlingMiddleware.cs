using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Core.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using Services.Logging;

namespace MiddleWares;

public class GlobalExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
    private readonly IExceptionLoggingService _exceptionLoggingService;

    public GlobalExceptionHandlingMiddleware(
        ILogger<GlobalExceptionHandlingMiddleware> logger,
        IExceptionLoggingService exceptionLoggingService
    )
    {
        _logger = logger;
        _exceptionLoggingService = exceptionLoggingService;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Remove("Server");
                context.Response.Headers.Remove("X-Powered-By");
                return Task.CompletedTask;
            });

            await next(context);
        }
        catch (OperationCanceledException)
        {
            // Request was cancelled by the client
            // Do NOT log, do NOT return error response
            // Just abort quietly
            return;
        }
        catch (InvalidOperationException exception)
            when (exception.InnerException is DbUpdateException dbEx && IsSnapshotConflict(dbEx))
        {
            await HandleExceptionAsync(context, dbEx);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, messageKey) = GetExceptionDetails(exception);

        // Log the exception
        _logger.LogError(exception, "Exception occurred: {MessageKey} - {Message}", messageKey, exception.Message);

        // Log exception to external service/file
        var requestPath = context.Request.Path.Value;
        var userId = context.User?.FindFirstValue("uid");
        await _exceptionLoggingService.LogExceptionAsync(exception, requestPath, userId);

        // Prepare the response
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var defaultMessage = ErrorMessages.GetDefaultMessage(messageKey);
        var response = ApiResponse<string>.Fail(messageKey, defaultMessage);

        var jsonResponse = JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );

        await context.Response.WriteAsync(jsonResponse);
    }

    private static (HttpStatusCode statusCode, string messageKey) GetExceptionDetails(Exception exception)
    {
        return exception switch
        {
            FluentValidation.ValidationException validationException => (
                HttpStatusCode.BadRequest,
                validationException.Message
            ),
            CustomException customEx => (customEx.StatusCode, customEx.Message),

            // Handle specific .NET exceptions with predefined message keys
            ArgumentNullException => (HttpStatusCode.BadRequest, ErrorMessages.BadRequest_MissingParameter),
            ArgumentException => (HttpStatusCode.BadRequest, ErrorMessages.BadRequest_InvalidArgument),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, ErrorMessages.Auth_AccessDenied),
            NotImplementedException => (HttpStatusCode.NotImplemented, ErrorMessages.Server_NotImplemented),
            TimeoutException => (HttpStatusCode.RequestTimeout, ErrorMessages.Server_Timeout),
            InvalidOperationException => (HttpStatusCode.BadRequest, ErrorMessages.Server_InvalidOperation),

            // Unique index/constraint violation: another record already has the same value
            DbUpdateException dbEx when IsUniqueViolation(dbEx) => (
                HttpStatusCode.Conflict,
                ErrorMessages.DuplicateRecord
            ),
            DbUpdateConcurrencyException or DbUpdateException => (
                HttpStatusCode.Conflict,
                ErrorMessages.RecordModifiedByAnotherUser
            ),

            // Default case for unhandled exceptions
            _ => (HttpStatusCode.InternalServerError, ErrorMessages.Server_InternalError),
        };
    }

    private static bool IsSnapshotConflict(DbUpdateException dbEx)
    {
        return dbEx.InnerException is SqlException sqlEx && sqlEx.Number == 3960;
    }

    // SQL Server: 2601 = duplicate key in a unique index, 2627 = unique/primary key constraint violation
    private static bool IsUniqueViolation(DbUpdateException dbEx)
    {
        return dbEx.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627);
    }
}
