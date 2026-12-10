using core.Models.Services;
using core.Models.Services.Summit.Seminars;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Commands.Create;

public sealed record CreateSeminarCommand(CreateSeminarModel Model) : IRequest<ApplicationRequestResponseModel>;
