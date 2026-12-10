using core.Models.Services;
using core.Models.Services.Exhibition.Informatives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.Modification.Command.Create;

public sealed record CreateInformativeModificationCommand(InformativeModificationCreateModel concatedModel)
    : IRequest<ApplicationRequestResponseModel>;
