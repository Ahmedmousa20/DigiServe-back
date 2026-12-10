using MediatR;

namespace services.Modules.Payments.Invoices.Commands.GuaranteeForLinkedAccount;

public sealed record GuaranteeInvoiceFromSaddadForLinkedAccountCommand(int LinkedAccountId, int InvoiceId) : IRequest;
