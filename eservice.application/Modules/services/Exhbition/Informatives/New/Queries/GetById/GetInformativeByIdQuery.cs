using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Queries.GetById;

public sealed record GetInformativeByIdQuery(int id) : IRequest<InformativeDetailsModel>;
