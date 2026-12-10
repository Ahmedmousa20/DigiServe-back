using core.Models.services;
using MediatR;

namespace services.Modules.services.EventManagers.Queries.GetById;

public sealed record GetEventManagerByIdQuery(int Id) : IRequest<EventManagerModel>;
