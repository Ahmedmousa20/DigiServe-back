using core.Models.Services;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Create;

public sealed record CreateAccompanyingConsumptiveModificationCommand(
    AccompanyingConsumptiveModificationCreateModel concatedModel
) : IRequest<ApplicationRequestResponseModel>;
