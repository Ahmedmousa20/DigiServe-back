using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetByRequestNumber;

public sealed record GetGatheringByRequestNumberQuery(string RequestNumber) : IRequest<GatheringReadModel>;
