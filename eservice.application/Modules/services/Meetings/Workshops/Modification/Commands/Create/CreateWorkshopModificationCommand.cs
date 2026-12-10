using core.Models.Services;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.Create;

public sealed record CreateWorkshopModificationCommand(CreateWorkshopModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
