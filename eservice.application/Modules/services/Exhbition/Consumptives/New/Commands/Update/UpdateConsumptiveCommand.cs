using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Update;

public sealed record UpdateConsumptiveCommand(CreateConsumptiveModel Model) : IRequest<ApplicationRequestResponseModel>;
