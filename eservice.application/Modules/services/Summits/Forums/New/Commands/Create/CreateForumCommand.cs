using core.Models.Services;
using core.Models.Services.Summit.Forums;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Commands.Create;

public sealed record CreateForumCommand(CreateForumModel Model) : IRequest<ApplicationRequestResponseModel>;
