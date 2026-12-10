using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetDraft;

public record GetAccompanyingCommercialModificationDraftQuery(string RequestNumber)
    : IRequest<AccompanyingCommercialModificationConcatedModel>;
