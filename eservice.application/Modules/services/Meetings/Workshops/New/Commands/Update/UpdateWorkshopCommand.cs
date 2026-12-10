using core.Models.Services;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Commands.Update;

public sealed record UpdateWorkshopCommand(CreateWorkshopModel Model) : IRequest<ApplicationRequestResponseModel>;
