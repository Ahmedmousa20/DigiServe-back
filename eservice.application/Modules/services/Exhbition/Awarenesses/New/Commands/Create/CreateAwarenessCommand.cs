using core.Models.Services.Exhibition.Awarenesses;
using MediatR;

namespace services.Modules.services.Exhbition.Awarenesses.New.Commands.Create;

public sealed record CreateAwarenessCommand(CreateAwarenessModel Model) : IRequest<CreateAwarenessModel>;
