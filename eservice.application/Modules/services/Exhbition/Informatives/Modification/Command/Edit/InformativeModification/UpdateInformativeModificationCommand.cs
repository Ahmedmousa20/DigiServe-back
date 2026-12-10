using core.Models.Services;
using core.Models.Services.Exhibition.Informatives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.Modification.Command.Edit.InformativeModification;

public sealed record UpdateInformativeModificationCommand(InformativeModificationCreateModel ConcatedModels)
    : IRequest<ApplicationRequestResponseModel>;
