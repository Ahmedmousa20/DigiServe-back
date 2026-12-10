using core.Models.Services.Summit.AccompanyingCommercial.New;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetByRequestNumber;

public sealed record GetAccompanyingCommercialByRequestNumberQuery(string RequestNumber)
    : IRequest<CreateAccompanyingCommercialModel>;
