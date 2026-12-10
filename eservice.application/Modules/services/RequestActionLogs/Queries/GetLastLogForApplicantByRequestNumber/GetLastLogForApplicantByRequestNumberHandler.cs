using AutoMapper;
using core.Models.Services.RequestActionLogs;
using infra.Repository.Modules.Services.RequestActionLogs;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.RequestActionLogs.Queries.GetLastLogForApplicantByRequestNumber;

public sealed record GetLastLogForApplicantByRequestNumberHandler(
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper
) : IRequestHandler<GetLastLogForApplicantByRequestNumberQuery, RequestActionLogModel>
{
    public async Task<RequestActionLogModel> Handle(
        GetLastLogForApplicantByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var log = (
            await requestActionLogRepository.FindByConditionAsync(x =>
                x.RequestNumber == request.requestNumber
                && x.FkActionTypeId == (int)ApplicationInboxActionType.RequestReturnedToApplicant
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        return mapper.Map<RequestActionLogModel>(log);
    }
}
