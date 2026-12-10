using core.Abstractions;
using MediatR;

namespace services.Modules.services.Cancellation.Events.CancellationRequestApproved;

public sealed record CancellationRequestApprovedEvent() : DomainEvent, INotification;
