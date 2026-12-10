using core.Models.Services;
using core.Models.Services.Summit.Conferences;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Commands.Create;

public sealed record CreateConferenceCommand(CreateConferenceModel Model) : IRequest<ApplicationRequestResponseModel>;
