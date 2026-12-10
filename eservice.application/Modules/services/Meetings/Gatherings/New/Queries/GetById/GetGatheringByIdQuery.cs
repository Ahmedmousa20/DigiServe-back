using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetById;

public sealed record GetGatheringByIdQuery(int Id) : IRequest<GatheringReadModel>;
