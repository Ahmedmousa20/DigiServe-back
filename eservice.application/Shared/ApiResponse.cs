namespace eservice_api.Controllers.Shared;

public class ApiResponse
{
    public int Status { get; set; }
    public string Message { get; set; }
    public object? Data { get; set; }

    public ApiResponse(int status, string? message = null, object? data = null)
    {
        Status = status;
        Message = message ?? GetDefaultMessageForStatusCode(status);
        Data = data;
    }

    private static string GetDefaultMessageForStatusCode(int statusCode) =>
        statusCode switch
        {
            200 => "Success",
            201 => "Created",
            204 => "No Content",
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            500 => "Internal Server Error",
            _ => "An unexpected error occurred",
        };
}
