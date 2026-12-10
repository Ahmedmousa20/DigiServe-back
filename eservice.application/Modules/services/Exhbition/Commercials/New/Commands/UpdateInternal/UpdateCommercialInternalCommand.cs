using core.Models.Services.Exhibition.Commercials.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.UpdateInternal;

public sealed record UpdateCommercialInternalCommand(CommercialDetailsModel Model) : IRequest;
