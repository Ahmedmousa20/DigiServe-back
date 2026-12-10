using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachInformativeCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
