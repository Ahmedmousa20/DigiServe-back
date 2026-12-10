using core.Models.Services;
using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Create;

public sealed record CreateConferenceModificationCommand(ConferenceModificationCreateModel concatedModel)
    : IRequest<ApplicationRequestResponseModel>;
