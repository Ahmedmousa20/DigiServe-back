using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;

internal sealed class GuaranteeRequestApplicationByRequestNumberHandler
    : IRequestHandler<GuaranteeRequestApplicationByRequestNumberQuery>
{
    public Task Handle(GuaranteeRequestApplicationByRequestNumberQuery request, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
