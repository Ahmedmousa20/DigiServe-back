using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetToComplete;

public sealed record GetGatheringModificationToCompleteDataQuery(string RequestNumber)
    : IRequest<GatheringModificationRequirementsCompletionModel>;
