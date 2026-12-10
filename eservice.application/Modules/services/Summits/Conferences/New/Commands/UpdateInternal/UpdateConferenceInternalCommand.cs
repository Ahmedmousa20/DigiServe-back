using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Commands.UpdateInternal;

public sealed record UpdateConferenceInternalCommand(ConferenceDetailsModel Model) : IRequest;
