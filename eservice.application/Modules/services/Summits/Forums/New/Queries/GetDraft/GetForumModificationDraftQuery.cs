using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Queries.GetDraft;

public record GetForumModificationDraftQuery(string RequestNumber) : IRequest<ForumModificationConcatedModel>;
