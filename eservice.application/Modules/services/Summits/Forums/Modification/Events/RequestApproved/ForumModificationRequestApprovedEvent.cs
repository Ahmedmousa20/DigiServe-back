using core.Abstractions;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Events.RequestApproved;

public sealed record ForumModificationRequestApprovedEvent() : DomainEvent, INotification;
