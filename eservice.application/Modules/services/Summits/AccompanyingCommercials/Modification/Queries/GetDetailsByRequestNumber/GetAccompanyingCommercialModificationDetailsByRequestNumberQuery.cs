using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetDetailsByRequestNumber;

public sealed record GetAccompanyingCommercialModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<AccompanyingCommercialModificationConcatedModel>;
