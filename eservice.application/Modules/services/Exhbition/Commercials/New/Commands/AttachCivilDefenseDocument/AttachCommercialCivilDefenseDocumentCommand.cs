using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachCommercialCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
