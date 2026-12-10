using MediatR;

namespace services.Modules.Admin.Master.Rate.Queries.GetRateStatistics;

public sealed record GetRateStatisticsQuery(DateTime? CreationDate) : IRequest<object>;
