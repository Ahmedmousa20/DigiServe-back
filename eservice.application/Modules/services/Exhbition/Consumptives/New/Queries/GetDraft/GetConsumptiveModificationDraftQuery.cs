using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Queries.GetDraft;

public record GetConsumptiveModificationDraftQuery(string RequestNumber)
    : IRequest<ConsumptiveModificationConcatedModel>;
