using System.Net;

namespace Core.Exceptions;

// Authentication related exceptions
public class AuthenticationException : CustomException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.Unauthorized;

    // public override int ErrorCode => 1001;

    public AuthenticationException(string messageKey)
        : base(messageKey) { }

    public AuthenticationException(string messageKey, Exception innerException)
        : base(messageKey, innerException) { }
}
