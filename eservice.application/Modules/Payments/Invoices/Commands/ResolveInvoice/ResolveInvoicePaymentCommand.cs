using core.Models.Payments;
using Core.SharedModels.Response;
using MediatR;

public record ResolveInvoicePaymentCommand(PayInvoiceModel Model)
    : IRequest<ApiResponse<InvoiceModel>>;
