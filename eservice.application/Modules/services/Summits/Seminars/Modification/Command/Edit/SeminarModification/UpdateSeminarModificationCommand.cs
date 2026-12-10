using core.Models.Services;
using core.Models.Services.Summit.Seminars.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Command.Edit.SeminarModification;

public sealed record UpdateSeminarModificationCommand(SeminarModificationCreateModel ConcatedModels)
    : IRequest<ApplicationRequestResponseModel>;
