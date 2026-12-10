using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestAssignedToEmployee;

public sealed record ApplicationInboxRequestAssignedToEmployeeEvent : DomainEvent, INotification
{
    public string AssignedUserId { get; set; }
}
