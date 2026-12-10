using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.InvoiceExpired;

public sealed record ApplicationInboxRequestInvoiceExpiredEvent(int InvoiceId) : INotification;
