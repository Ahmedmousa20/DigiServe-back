using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.UpdateInternal;

public sealed record UpdateConsumptiveInternalCommand(ConsumptiveDetailsModel Model) : IRequest;
