using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialModification;

public sealed record UpdateCommercialModificationCommand(CommercialModificationCreateModel ConcatedModels)
    : IRequest<ApplicationRequestResponseModel>;
