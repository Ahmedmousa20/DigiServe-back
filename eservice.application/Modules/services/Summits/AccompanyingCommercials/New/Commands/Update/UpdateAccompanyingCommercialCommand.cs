using core.Models.Services;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Update;

public sealed record UpdateAccompanyingCommercialCommand(CreateAccompanyingCommercialModel Model)
    : IRequest<ApplicationRequestResponseModel>;
