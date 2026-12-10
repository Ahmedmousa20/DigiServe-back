using AutoMapper;
using core.Models.Services.RequestActionLogs;
using Core.SharedModels.Response;
using infra.Repository.Modules.Services.RequestActionLogs;
using MediatR;

namespace services.Modules.services.RequestActionLogs.Queries.GetAll;

internal sealed class GetAllRequestActionLogHandler(
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper
) : IRequestHandler<GetAllRequestActionLogQuery, PaginatedResult<RequestActionLogModel>>
{
    public async Task<PaginatedResult<RequestActionLogModel>> Handle(
        GetAllRequestActionLogQuery request,
        CancellationToken cancellationToken
    )
    {
        var logs = await requestActionLogRepository.GetRequestLogsAsync(
            request.PaginationParams,
            request.FilterParams,
            cancellationToken
        );

        return new PaginatedResult<RequestActionLogModel>()
        {
            List = mapper.Map<List<RequestActionLogModel>>(logs.List),
            PaginationInfo = logs.PaginationInfo,
        };
    }
}
