using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetCurrentCount;

public sealed record GetCurrentApplicationInboxRequestCountQuery() : IRequest<int>;
