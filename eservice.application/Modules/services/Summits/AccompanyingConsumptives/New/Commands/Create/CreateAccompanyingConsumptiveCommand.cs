using core.Models.Services;
using core.Models.Services.Summit.AccompanyingConsumptives;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.Create;

public sealed record CreateAccompanyingConsumptiveCommand(CreateAccompanyingConsumptiveModel Model)
    : IRequest<ApplicationRequestResponseModel>;
