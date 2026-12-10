using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Create;

public sealed record CreateConsumptiveCommand(CreateConsumptiveModel Model) : IRequest<ApplicationRequestResponseModel>;
