using core.Models.Services;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Update;

public sealed record UpdateGatheringCommand(CreateGatheringModel Model) : IRequest<ApplicationRequestResponseModel>;
