using core.Models.Services;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.Update;

public sealed record UpdateWorkshopModificationCommand(UpdateWorkshopModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
