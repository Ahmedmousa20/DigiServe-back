using core.Models.Services;
using core.Models.Services.Summit.AccompanyingConsumptives;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.Update;

public sealed record UpdateAccompanyingConsumptiveCommand(CreateAccompanyingConsumptiveModel Model)
    : IRequest<ApplicationRequestResponseModel>;
