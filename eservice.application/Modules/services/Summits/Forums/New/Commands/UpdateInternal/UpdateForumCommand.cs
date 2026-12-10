using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Commands.UpdateInternal;

public sealed record UpdateForumInternalCommand(ForumDetailsModel Model) : IRequest;
