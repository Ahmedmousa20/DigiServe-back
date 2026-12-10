using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetDraft;

public record GetAccompanyingConsumptiveModificationDraftQuery(string RequestNumber)
    : IRequest<AccompanyingConsumptiveModificationConcatedModel>;
