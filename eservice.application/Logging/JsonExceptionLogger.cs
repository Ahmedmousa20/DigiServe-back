using System.Text.Json;
using Core.Models.Logging;
using Microsoft.AspNetCore.Hosting;

namespace Services.Logging;

public class ExceptionLoggingService : IExceptionLoggingService
{
    private readonly string _logFilePath;
    private readonly SemaphoreSlim _semaphore;
    private readonly JsonSerializerOptions _jsonOptions;

    public ExceptionLoggingService(IWebHostEnvironment environment)
    {
        var logsDirectory = Path.Combine(environment.ContentRootPath, "Logs");
        Directory.CreateDirectory(logsDirectory);

        _logFilePath = Path.Combine(logsDirectory, "exceptions.json");
        _semaphore = new SemaphoreSlim(1, 1);

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
    }

    public async Task LogExceptionAsync(
        Exception exception,
        string? requestPath = null,
        string? userId = null
    )
    {
        var logEntry = new ExceptionLogEntry
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            ExceptionType = exception.GetType().Name,
            Message = exception.Message,
            StackTrace = exception.StackTrace,
            InnerExceptionMessage = exception.InnerException?.Message,
            InnerExceptionType = exception.InnerException?.GetType().Name,
            RequestPath = requestPath,
            UserId = userId,
            Source = exception.Source,
        };

        await _semaphore.WaitAsync();
        try
        {
            var existingLogs = await ReadExistingLogsAsync();
            existingLogs.Add(logEntry);

            // Keep only the last 1000 entries to prevent file from growing too large
            if (existingLogs.Count > 1000)
            {
                existingLogs.RemoveRange(0, existingLogs.Count - 1000);
            }

            var json = JsonSerializer.Serialize(existingLogs, _jsonOptions);
            await File.WriteAllTextAsync(_logFilePath, json);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<ExceptionLogEntry>> GetRecentLogsAsync(int count = 10)
    {
        await _semaphore.WaitAsync();
        try
        {
            var allLogs = await ReadExistingLogsAsync();
            return allLogs.OrderByDescending(x => x.Timestamp).Take(count).ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<ExceptionLogEntry>> GetLogsByDateRangeAsync(DateTime from, DateTime to)
    {
        await _semaphore.WaitAsync();
        try
        {
            var allLogs = await ReadExistingLogsAsync();
            return allLogs
                .Where(x => x.Timestamp >= from && x.Timestamp <= to)
                .OrderByDescending(x => x.Timestamp)
                .ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<ExceptionLogEntry>> GetLogsByTypeAsync(string exceptionType)
    {
        await _semaphore.WaitAsync();
        try
        {
            var allLogs = await ReadExistingLogsAsync();
            return allLogs
                .Where(x =>
                    x.ExceptionType.Equals(exceptionType, StringComparison.OrdinalIgnoreCase)
                )
                .OrderByDescending(x => x.Timestamp)
                .ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task ClearLogsAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            if (File.Exists(_logFilePath))
            {
                await File.WriteAllTextAsync(_logFilePath, "[]");
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task<List<ExceptionLogEntry>> ReadExistingLogsAsync()
    {
        if (!File.Exists(_logFilePath))
        {
            return new List<ExceptionLogEntry>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(_logFilePath);
            return JsonSerializer.Deserialize<List<ExceptionLogEntry>>(json, _jsonOptions)
                ?? new List<ExceptionLogEntry>();
        }
        catch
        {
            // If file is corrupted, start fresh
            return new List<ExceptionLogEntry>();
        }
    }
}
