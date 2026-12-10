using core.Models.Services.Summit.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.UpdateInternal;

public sealed record UpdateAccompanyingCommercialInternalCommand(SummitDetailsModel Model) : IRequest;
