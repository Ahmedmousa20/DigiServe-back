using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Create;

public sealed record CreateCommercialCommand(CreateCommercialModel Model) : IRequest<ApplicationRequestResponseModel>;
