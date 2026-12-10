using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestPendingForInvoicePayment;

public sealed record ApplicationInboxRequestPendingForInvoicePaymentEvent : DomainEvent, INotification;
