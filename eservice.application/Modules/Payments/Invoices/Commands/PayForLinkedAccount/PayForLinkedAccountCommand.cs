using core.Models.Payments;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Payments.Invoices.Commands.PayForLinkedAccount;

public sealed record PayForLinkedAccountCommand(PayInvoiceModel Model)
    : IRequest<ApiResponse<InvoiceModel>>;
