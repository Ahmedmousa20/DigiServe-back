using core.Models.Services.Exhibition.Commercials.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Queries.GetDetailsByRequestNumber;

public class GetCommercialDetailsByRequestNumberQuery : IRequest<CommercialDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetCommercialDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
