using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumberAndFKServiceId;
public sealed record GetByRequestNumberAndFKServiceIdQuery(string RequestNumber,
    int FkServiceId) : IRequest<object?>;

