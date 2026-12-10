using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Update;

public sealed record UpdateCommercialCommand(CreateCommercialModel Model) : IRequest<ApplicationRequestResponseModel>;
