using core.Models.Services;
using core.Models.Services.Summit.Seminars;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Commands.Update;

public sealed record UpdateSeminarCommand(CreateSeminarModel Model) : IRequest<ApplicationRequestResponseModel>;
