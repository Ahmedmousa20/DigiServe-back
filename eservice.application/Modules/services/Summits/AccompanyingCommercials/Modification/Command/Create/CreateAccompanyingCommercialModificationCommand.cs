using core.Models.Services;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Create;

public sealed record CreateAccompanyingCommercialModificationCommand(
    AccompanyingCommercialModificationCreateModel concatedModel
) : IRequest<ApplicationRequestResponseModel>;
