using core.Models.Services;
using core.Models.Services.Summit.Seminars.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Command.Create;

public sealed record CreateSeminarModificationCommand(SeminarModificationCreateModel concatedModel)
    : IRequest<ApplicationRequestResponseModel>;
