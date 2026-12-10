using core.Models.Services;
using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceModificationHandler;

public sealed record UpdateConferenceModificationCommand(ConferenceModificationCreateModel ConcatedModels)
    : IRequest<ApplicationRequestResponseModel>;
