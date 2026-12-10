using core.Abstractions;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Events.RequestApproved;

public sealed record ConferenceModificationRequestApprovedEvent() : DomainEvent, INotification;
