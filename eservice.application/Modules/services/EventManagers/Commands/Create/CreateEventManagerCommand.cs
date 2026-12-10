using core.Models.services;
using MediatR;

namespace services.Modules.services.EventManagers.Commands.Create;

public sealed record CreateEventManagerCommand(CreateOrUpdateEventManagerModel Model) : IRequest<EventManagerModel>;
