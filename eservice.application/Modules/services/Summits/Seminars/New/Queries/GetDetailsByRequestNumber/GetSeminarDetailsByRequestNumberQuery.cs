using core.Models.Services.Summit.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Queries.GetDetailsByRequestNumber;

public class GetSeminarDetailsByRequestNumberQuery : IRequest<SummitDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetSeminarDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
