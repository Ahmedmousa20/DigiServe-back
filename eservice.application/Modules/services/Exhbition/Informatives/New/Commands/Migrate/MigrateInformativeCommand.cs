using core.Models.Services;
using core.Models.Services.Exhibition.Informatives.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Migrate;

public sealed record MigrateInformativeCommand(MigrateInformativeModel Model)
    : IRequest<ApplicationRequestResponseModel>;
