using core.Models.Services.Summit.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Commands.UpdateInternal;

public sealed record UpdateSeminarInternalCommand(SummitDetailsModel Model) : IRequest;
