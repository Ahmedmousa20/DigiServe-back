using core.Models.Services;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.Create;

public sealed record CreateGatheringModificationCommand(CreateGatheringModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
