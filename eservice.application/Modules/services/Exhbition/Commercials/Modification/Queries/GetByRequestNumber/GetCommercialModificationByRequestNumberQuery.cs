using core.Models.Services.Exhibition.Commercials.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Queries.GetByRequestNumber;

public sealed record GetCommercialModificationByRequestNumberQuery(string requestNumber)
    : IRequest<CommercialModificationReadModel>;
