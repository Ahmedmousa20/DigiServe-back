using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Update;

public sealed record UpdateGatheringInternalCommand(UpdateGatheringModel Model) : IRequest;
