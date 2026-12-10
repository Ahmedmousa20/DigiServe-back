using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetDetailsByRequestNumber;

public sealed record GetAccompanyingConsumptiveModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<AccompanyingConsumptiveModificationConcatedModel>;
