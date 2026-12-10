using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Migrate;

public sealed record MigrateConsumptiveCommand(MigrateConsumptiveModel Model)
    : IRequest<ApplicationRequestResponseModel>;
