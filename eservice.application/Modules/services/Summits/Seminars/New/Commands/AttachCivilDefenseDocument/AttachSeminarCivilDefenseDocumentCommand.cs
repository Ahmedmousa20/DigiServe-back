using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachSeminarCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
