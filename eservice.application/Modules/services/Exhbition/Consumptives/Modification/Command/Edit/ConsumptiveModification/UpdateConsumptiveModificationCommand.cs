using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveModification;

public sealed record UpdateConsumptiveModificationCommand(ConsumptiveModificationCreateModel ConcatedModels)
    : IRequest<ApplicationRequestResponseModel>;
