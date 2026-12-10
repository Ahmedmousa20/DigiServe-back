using core.Models.Services.Summit.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetDetailsByRequestNumber;

public class GetAccompanyingConsumptiveDetailsByRequestNumberQuery : IRequest<SummitDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetAccompanyingConsumptiveDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
