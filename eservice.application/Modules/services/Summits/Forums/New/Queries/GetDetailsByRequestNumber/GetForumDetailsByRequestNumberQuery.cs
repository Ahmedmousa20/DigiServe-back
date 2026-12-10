using core.Models.Services.Summit.Forums.Modification;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Queries.GetDetailsByRequestNumber;

public class GetForumDetailsByRequestNumberQuery : IRequest<ForumDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetForumDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
