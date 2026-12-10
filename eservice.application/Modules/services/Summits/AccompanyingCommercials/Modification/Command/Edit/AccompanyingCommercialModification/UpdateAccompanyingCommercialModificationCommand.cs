using core.Models.Services;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialModification;

public sealed record UpdateAccompanyingCommercialModificationCommand(
    AccompanyingCommercialModificationCreateModel ConcatedModels
) : IRequest<ApplicationRequestResponseModel>;
