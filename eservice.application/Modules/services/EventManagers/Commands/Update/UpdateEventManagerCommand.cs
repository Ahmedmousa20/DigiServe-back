using core.Models.services;
using MediatR;

namespace services.Modules.services.EventManagers.Commands.Update;

public sealed record UpdateEventManagerCommand(CreateOrUpdateEventManagerModel Model) : IRequest<EventManagerModel>;
