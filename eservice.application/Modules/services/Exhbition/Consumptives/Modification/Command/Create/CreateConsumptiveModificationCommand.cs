using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Create;

public sealed record CreateConsumptiveModificationCommand(ConsumptiveModificationCreateModel concatedModel)
    : IRequest<ApplicationRequestResponseModel>;
