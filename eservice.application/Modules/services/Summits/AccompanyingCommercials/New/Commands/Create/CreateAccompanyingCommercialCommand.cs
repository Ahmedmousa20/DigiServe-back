using core.Models.Services;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Create;

public sealed record CreateAccompanyingCommercialCommand(CreateAccompanyingCommercialModel Model)
    : IRequest<ApplicationRequestResponseModel>;
