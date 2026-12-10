using core.Abstractions;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestReturnedAfterModification;

public sealed record ApplicationInboxRequestReturnedAfterModificationEvent() : DomainEvent, INotification
{
    public Decision? Decision { get; set; }
}
