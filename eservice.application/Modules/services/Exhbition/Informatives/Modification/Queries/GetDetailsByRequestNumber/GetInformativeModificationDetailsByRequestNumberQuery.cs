using core.Models.Services.Exhibition.Informatives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.Modification.Queries.GetByRequestNumber;

public sealed record GetInformativeModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<InformativeModificationConcatedModel>;
