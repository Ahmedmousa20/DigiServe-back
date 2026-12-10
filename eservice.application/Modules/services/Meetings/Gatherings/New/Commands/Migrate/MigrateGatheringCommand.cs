using core.Models.Services;
using core.Models.Services.Meetings;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Migrate;

public sealed record MigrateGatheringCommand(MigrateMettingModel Model) : IRequest<ApplicationRequestResponseModel>;
