using core.Models.Services.Meetings.New.WriteModels.Internal;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Commands.UpdateInternal;

public sealed record UpdateWorkshopInternalCommend(UpdateInternalWorkshopModel Model) : IRequest;
