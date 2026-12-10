using System.Net;

namespace Core.Exceptions;

public class ConflictException : CustomException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.Conflict;

    // public override int ErrorCode => 1004;

    public ConflictException(string messageKey)
        : base(messageKey) { }

    public ConflictException(string messageKey, Exception innerException)
        : base(messageKey, innerException) { }
}
