using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetByRequestNumber;

public sealed record GetAccompanyingConsumptiveModificationByRequestNumberQuery(string requestNumber)
    : IRequest<AccompanyingConsumptiveModificationCreateModel>;
