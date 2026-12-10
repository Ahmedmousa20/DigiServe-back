using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Queries.GetByRequestNumber;

public sealed record GetConsumptiveModificationByRequestNumberQuery(string requestNumber)
    : IRequest<ConsumptiveModificationCreateModel>;
