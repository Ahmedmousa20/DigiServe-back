using AutoMapper;
using infra.Repository.Modules.Services.RequestActionLogs;
using MediatR;

namespace services.Modules.services.RequestActionLogs.Queries.GetLastLogByRequestNumber;

public sealed record GetLastLogByRequestNumberHandler(
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper
) : IRequestHandler<GetLastLogByRequestNumberQuery, object>
{
    public async Task<object> Handle(GetLastLogByRequestNumberQuery request, CancellationToken cancellationToken)
    {
        return await requestActionLogRepository.GetLastLogByRequestNumber(request.requestNumber, cancellationToken);
    }
}
