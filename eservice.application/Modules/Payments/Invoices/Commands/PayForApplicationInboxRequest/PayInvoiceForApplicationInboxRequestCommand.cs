using core.Models.Payments;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Payments.Invoices.Commands.PayForApplicationInboxRequest;

public sealed record PayInvoiceForApplicationInboxRequestCommand(PayInvoiceModel Model)
    : IRequest<ApiResponse<InvoiceModel>>;
