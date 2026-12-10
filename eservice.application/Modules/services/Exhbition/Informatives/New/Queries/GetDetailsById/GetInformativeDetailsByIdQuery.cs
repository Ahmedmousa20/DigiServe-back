using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Queries.GetDetailsById;

public class GetInformativeDetailsByIdQuery : IRequest<InformativeDetailsModel>
{
    public string RequestNumber { get; set; }

    public GetInformativeDetailsByIdQuery(string requestNumber) => RequestNumber = requestNumber;
}
