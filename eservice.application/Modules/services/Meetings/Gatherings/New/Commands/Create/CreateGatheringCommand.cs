using core.Models.Services;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Create;

public sealed record CreateGatheringCommand(CreateGatheringModel Model) : IRequest<ApplicationRequestResponseModel>;
