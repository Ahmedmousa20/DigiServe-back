using System.Text.Json;
using AutoMapper;
using core.Dtos;
using Core.SharedModels.Response;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace services.Modules.services.ExceptionLog.Queries.GetAll
{
    internal sealed class GetExceptionLogsQueryHandler(IMapper mapper, IWebHostEnvironment _env)
        : IRequestHandler<GetExceptionLogsQuery, PaginatedResult<ExceptionLogDto>>
    {
        public async Task<PaginatedResult<ExceptionLogDto>> Handle(
            GetExceptionLogsQuery request,
            CancellationToken cancellationToken
        )
        {
            var filePath = Path.Combine(_env.ContentRootPath, "logs/exceptions.json");

            if (!File.Exists(filePath))
                return new PaginatedResult<ExceptionLogDto>();

            var json = await File.ReadAllTextAsync(filePath, cancellationToken);

            //var logs =
            //    JsonSerializer.Deserialize<List<ExceptionLogDto>>(
            //        json,
            //        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            //    ) ?? new List<ExceptionLogDto>();

            ////for delete old exeption 30 days ago
            //var thresholdDate = DateTime.UtcNow.AddMonths(-1);
            //var filteredLogs = logs.Where(x => x.Timestamp >= thresholdDate).ToList();
            //var newJson = JsonSerializer.Serialize(filteredLogs, new JsonSerializerOptions { WriteIndented = true });
            //await File.WriteAllTextAsync(filePath, newJson, cancellationToken);

            var newlogs =
                JsonSerializer.Deserialize<List<ExceptionLogDto>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<ExceptionLogDto>();
            var totalCount = newlogs.Count;

            var pagedLogs = newlogs
                .OrderByDescending(x => x.Timestamp)
                .Skip((request.PaginationParams.PageNumber - 1) * request.PaginationParams.PageSize)
                .Take(request.PaginationParams.PageSize)
                .ToList();
            var mappedLogs = mapper.Map<List<ExceptionLogDto>>(pagedLogs);

            return new PaginatedResult<ExceptionLogDto>()
            {
                List = mappedLogs,
                PaginationInfo = new PagingInfo()
                {
                    CurrentPage = request.PaginationParams.PageNumber,
                    PageSize = request.PaginationParams.PageSize,
                    TotalItems = totalCount,
                },
            };
        }
    }
}
