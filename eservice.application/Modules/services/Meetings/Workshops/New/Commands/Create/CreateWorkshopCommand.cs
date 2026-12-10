using core.Models.Services;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Commands.Create;

public sealed record CreateWorkshopCommand(CreateWorkshopModel Model) : IRequest<ApplicationRequestResponseModel>;
