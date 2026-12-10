using MediatR;

namespace services.Modules.Payments.Invoices.Commands.CreateForLinkedAccount;

public sealed record CreateInvoiceForLinkedAccountCommand(int LinkedAccountId) : IRequest;
