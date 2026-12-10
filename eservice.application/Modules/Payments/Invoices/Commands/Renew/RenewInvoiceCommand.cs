using core.Models.Payments;
using MediatR;

namespace services.Modules.Payments.Invoices.Commands.Renew;

public sealed record RenewInvoiceCommand(int InvoiceId) : IRequest<InvoiceDetailsModel>;
