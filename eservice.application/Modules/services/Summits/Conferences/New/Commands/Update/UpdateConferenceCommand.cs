using core.Models.Services;
using core.Models.Services.Summit.Conferences;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Commands.Update;

public sealed record UpdateConferenceCommand(CreateConferenceModel Model) : IRequest<ApplicationRequestResponseModel>;
