using core.Models.Payments;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;

public sealed record GetExpiredInvoiceQuery(ExpiredInvoiceSearchBy SearchBy, string Value)
    : IRequest<InvoiceDetailsModel?>;
