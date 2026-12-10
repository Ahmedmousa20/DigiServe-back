using core.Models.Services;
using core.Models.Services.Summit.Forums;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Commands.Update;

public sealed record UpdateForumCommand(CreateForumModel Model) : IRequest<ApplicationRequestResponseModel>;
