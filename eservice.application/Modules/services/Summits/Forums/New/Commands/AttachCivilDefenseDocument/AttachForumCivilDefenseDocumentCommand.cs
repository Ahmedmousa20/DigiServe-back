using core.Models.Services.Exhibition.New;
using eservice_api.Controllers.Shared;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Commands.AttachCivilDefenseDocument;

public sealed record AttachForumCivilDefenseDocumentCommand(AttachCivilDefenseDocumentModel Model)
    : IRequest<ApiResponse>;
