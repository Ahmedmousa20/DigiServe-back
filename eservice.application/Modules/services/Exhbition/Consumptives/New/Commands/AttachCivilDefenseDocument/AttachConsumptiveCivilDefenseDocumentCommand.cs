using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachConsumptiveCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
