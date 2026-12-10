using Core.Models.Logging;

namespace Services.Logging;

public interface IExceptionLoggingService
{
    Task LogExceptionAsync(Exception exception, string? requestPath = null, string? userId = null);
    Task<List<ExceptionLogEntry>> GetRecentLogsAsync(int count = 10);
    Task<List<ExceptionLogEntry>> GetLogsByDateRangeAsync(DateTime from, DateTime to);
    Task<List<ExceptionLogEntry>> GetLogsByTypeAsync(string exceptionType);
    Task ClearLogsAsync();
}
