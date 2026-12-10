using core.Models.Services;
using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Command.Create;
public sealed record CreateForumModificationCommand(ForumModificationCreateModel concatedModel)
    : IRequest<ApplicationRequestResponseModel>;
