using System.Net;

namespace Core.Exceptions;

// Business logic validation exceptions
public class BusinessValidationExceptionWiithStatusCode : CustomException
{
    public override HttpStatusCode StatusCode { get; }

    public BusinessValidationExceptionWiithStatusCode(
        string messageKey,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest
    )
        : base(messageKey)
    {
        StatusCode = statusCode;
    }

    public BusinessValidationExceptionWiithStatusCode(
        string messageKey,
        Exception innerException,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest
    )
        : base(messageKey, innerException)
    {
        StatusCode = statusCode;
    }
}
