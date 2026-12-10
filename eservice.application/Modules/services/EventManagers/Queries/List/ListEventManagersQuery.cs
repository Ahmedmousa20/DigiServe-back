using core.Models.services;
using MediatR;

namespace services.Modules.services.EventManagers.Queries.List;

public sealed record ListEventManagersQuery : IRequest<IEnumerable<CreateOrUpdateEventManagerModel>>;
