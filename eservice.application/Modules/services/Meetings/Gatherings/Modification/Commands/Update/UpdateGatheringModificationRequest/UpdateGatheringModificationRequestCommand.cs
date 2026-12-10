using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.Update.UpdateGatheringModificationRequest;

public sealed record UpdateGatheringModificationRequestCommand(
    int Id,
    core.Models.Services.Meetings.Gatherings.Modification.WriteModels.UpdateGatheringModificationRequest Request
) : IRequest<bool>;
