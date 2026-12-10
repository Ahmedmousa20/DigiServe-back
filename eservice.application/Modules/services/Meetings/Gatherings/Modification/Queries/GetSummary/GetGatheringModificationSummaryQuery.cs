using core.Models.Services.Meetings.Gatherings.Modification.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetSummary;

public sealed record GetGatheringModificationSummaryQuery(string requestNumber)
    : IRequest<GatheringModificationSummaryReadModel?>;
