using core.Abstractions;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Events.RequestApproved;

public sealed record AccompanyingCommercialModificationRequestApprovedEvent() : DomainEvent, INotification;
