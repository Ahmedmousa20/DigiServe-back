using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetToComplete;

public sealed record GetGatheringToCompleteDataQuery(string RequestNumber)
    : IRequest<GatheringRequirementsCompletionModel>;
