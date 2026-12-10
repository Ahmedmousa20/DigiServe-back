using System.Net;

namespace Core.Exceptions;

// External service exceptions
public class ExternalServiceException : CustomException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.BadGateway;

    // public override int ErrorCode => 1006;

    public ExternalServiceException(string messageKey)
        : base(messageKey) { }

    public ExternalServiceException(string messageKey, Exception innerException)
        : base(messageKey, innerException) { }
}
