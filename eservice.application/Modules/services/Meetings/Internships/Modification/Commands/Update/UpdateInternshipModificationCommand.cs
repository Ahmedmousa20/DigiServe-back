using core.Models.Services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.Update;

public sealed record UpdateInternshipModificationCommand(UpdateInternshipModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
