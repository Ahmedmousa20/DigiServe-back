using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetByRequestNumber;

public sealed record GetAccompanyingCommercialModificationByRequestNumberQuery(string requestNumber)
    : IRequest<AccompanyingCommercialModificationCreateModel>;
