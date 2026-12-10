using core.Models.Services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.Create;

public sealed record CreateInternshipModificationCommand(CreateInternshipModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
