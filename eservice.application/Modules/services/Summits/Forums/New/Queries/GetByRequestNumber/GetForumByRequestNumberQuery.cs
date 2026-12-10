using core.Models.Services.Summit.Forums;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Queries.GetByRequestNumber;

public sealed record GetForumByRequestNumberQuery(string RequestNumber) : IRequest<CreateForumModel>;
