using core.Models.Services;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveModification;

public sealed record UpdateAccompanyingConsumptiveModificationCommand(
    AccompanyingConsumptiveModificationCreateModel ConcatedModels
) : IRequest<ApplicationRequestResponseModel>;
