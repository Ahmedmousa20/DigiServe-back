using core.Models.Services;
using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumModificationHandler;
public sealed record UpdateForumModificationCommand(ForumModificationCreateModel ConcatedModels)
    : IRequest<ApplicationRequestResponseModel>;
