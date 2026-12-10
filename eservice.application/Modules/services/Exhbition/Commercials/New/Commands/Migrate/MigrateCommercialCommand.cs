using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Migrate;

public sealed record MigrateCommercialCommand(MigrateCommercialModel Model) : IRequest<ApplicationRequestResponseModel>;
