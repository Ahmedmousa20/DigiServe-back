using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Queries.GetDetailsByRequestNumber;

public class GetConsumptiveDetailsByRequestNumberQuery : IRequest<ConsumptiveDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetConsumptiveDetailsByRequestNumberQuery(string requestNumber) => RequestNumber = requestNumber;
}
