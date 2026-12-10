using core.Models.Services.Summit.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetDetailsByRequestNumber;

public class GetAccompanyingCommercialDetailsByRequestNumberQuery : IRequest<SummitDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetAccompanyingCommercialDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
