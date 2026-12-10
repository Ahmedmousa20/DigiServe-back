using infra.Repository.Modules.Admin.Master;
using MediatR;

namespace services.Modules.Admin.Master.Rate.Queries.GetRateStatistics;

internal sealed class GetRateStatisticsHandler(IRateRepository rateRepository)
    : IRequestHandler<GetRateStatisticsQuery, object>
{
    public async Task<object> Handle(
        GetRateStatisticsQuery request,
        CancellationToken cancellationToken
    ) => await rateRepository.GetRateStatisticsAsync(request.CreationDate, cancellationToken);
}
