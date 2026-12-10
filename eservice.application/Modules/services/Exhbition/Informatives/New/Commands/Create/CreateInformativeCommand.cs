using core.Models.Services;
using core.Models.services.Exhibition.Informatives;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Create;

public sealed record CreateInformativeCommand(InformativeModel Model) : IRequest<ApplicationRequestResponseModel>;
