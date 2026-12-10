using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Queries.GetByRequestNumber;
public sealed record GetForumModificationByRequestNumberQuery(string requestNumber)
    : IRequest<ForumModificationCreateModel>;
