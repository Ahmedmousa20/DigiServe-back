using core.Models.Services;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.Update;

public sealed record UpdateInternshipCommand(CreateInternshipModel Model) : IRequest<ApplicationRequestResponseModel>;
