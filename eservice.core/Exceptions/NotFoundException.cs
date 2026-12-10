using System.Net;

namespace Core.Exceptions;

public class NotFoundException : CustomException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.NotFound;

    // public override int ErrorCode => 1003;

    public NotFoundException(string messageKey)
        : base(messageKey) { }

    public NotFoundException(string messageKey, Exception innerException)
        : base(messageKey, innerException) { }
}
