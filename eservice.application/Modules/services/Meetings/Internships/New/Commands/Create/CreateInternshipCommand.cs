using core.Models.Services;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.Create;

public sealed record CreateInternshipCommand(CreateInternshipModel Model) : IRequest<ApplicationRequestResponseModel>;
