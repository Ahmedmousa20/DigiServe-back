using core.Models.Services;
using core.Models.Services.Meetings;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Commands.Migrate;

public sealed record MigrateWorkshopCommand(MigrateMettingModel Model) : IRequest<ApplicationRequestResponseModel>;
