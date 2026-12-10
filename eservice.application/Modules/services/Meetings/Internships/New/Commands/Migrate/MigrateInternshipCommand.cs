using core.Models.Services;
using core.Models.services.Meetings.Internships.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.Migrate;

public sealed record MigrateInternshipCommand(MigrateInternshipModel Model) : IRequest<ApplicationRequestResponseModel>;
