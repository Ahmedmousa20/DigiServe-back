using System.Net;

namespace Core.Exceptions;

// Base custom exception class
public abstract class CustomException : Exception
{
    public abstract HttpStatusCode StatusCode { get; }

    // public abstract int ErrorCode { get; }

    protected CustomException(string messageKey)
        : base(messageKey) { }

    protected CustomException(string messageKey, Exception innerException)
        : base(messageKey, innerException) { }
}
