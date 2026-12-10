using core.Models.Services;
using core.Models.services.Exhibition.Informatives;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Update;

public sealed record UpdateInformativeCommand(InformativeModel Model) : IRequest<ApplicationRequestResponseModel>;
