using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Queries.GetDetailsByRequestNumber;

public class GetConferenceDetailsByRequestNumberQuery : IRequest<ConferenceDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetConferenceDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
