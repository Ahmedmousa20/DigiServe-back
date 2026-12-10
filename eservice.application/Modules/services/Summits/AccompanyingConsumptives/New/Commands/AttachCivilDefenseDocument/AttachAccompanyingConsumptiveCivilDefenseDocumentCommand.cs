using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachAccompanyingConsumptiveCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
