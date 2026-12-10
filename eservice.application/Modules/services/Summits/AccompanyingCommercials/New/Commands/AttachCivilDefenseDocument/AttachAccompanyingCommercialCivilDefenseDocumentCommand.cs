using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachAccompanyingCommercialCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
