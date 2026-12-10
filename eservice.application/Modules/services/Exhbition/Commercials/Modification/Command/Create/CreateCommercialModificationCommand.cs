using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Command.Create;

public sealed record CreateCommercialModificationCommand(CommercialModificationCreateModel concatedModel)
    : IRequest<ApplicationRequestResponseModel>;
