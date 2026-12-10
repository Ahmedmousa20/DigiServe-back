using core.Models.Services.Summit.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.UpdateInternal;

public sealed record UpdateAccompanyingConsumptiveInternalCommand(SummitDetailsModel Model) : IRequest;
