using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Events.InvoiceExpired;

public sealed record LinkedAccountInvoiceExpiredEvent(int InvoiceId) : INotification;
