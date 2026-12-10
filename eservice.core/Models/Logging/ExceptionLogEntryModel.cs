namespace Core.Models.Logging;

public class ExceptionLogEntry
{
    public Guid Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string ExceptionType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? StackTrace { get; set; }
    public string? InnerExceptionMessage { get; set; }
    public string? InnerExceptionType { get; set; }
    public string? RequestPath { get; set; }
    public string? UserId { get; set; }
    public string? Source { get; set; }
}
