using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Queries.GetByRequestNumber;

public sealed record GetConsumptiveModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<ConsumptiveModificationConcatedModel>;
