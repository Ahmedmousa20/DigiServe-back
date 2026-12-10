namespace eservice.application.Enum;

public class StatusCode
{
    public enum StatusCodeValue
    {
        Unauthorized = 401,
        denied = 403,
        Success = 200,
        Not_Found = 404,
        No_Content = 204,
        Forbidden = 403,
        Internal_Server_Error = 500,
        Bad_Request = 400,
        NotFound = 501,
    }
}
