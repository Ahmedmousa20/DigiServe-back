using core.Models.Services.Summit.AccompanyingConsumptives;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetByRequestNumber;

public sealed record GetAccompanyingConsumptiveByRequestNumberQuery(string RequestNumber)
    : IRequest<CreateAccompanyingConsumptiveModel>;
