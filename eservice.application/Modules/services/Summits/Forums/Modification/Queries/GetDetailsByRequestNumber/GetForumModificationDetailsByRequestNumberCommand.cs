using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Queries.GetDetailsByRequestNumber;
public sealed record GetForumModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<ForumModificationConcatedModel>;
