using MediatR;

namespace services.Modules.Payments.Invoices.Commands.GuaranteeForApplicationInboxRequest;

public sealed record GuaranteeInvoiceFromSaddadForApplicationInboxRequestCommand(
    int ApplicationInboxRequestId,
    int InvoiceId
) : IRequest;
