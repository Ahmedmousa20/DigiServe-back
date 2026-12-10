using MediatR;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Commands.CreateForApplicationInboxRequest;

public sealed record CreateInvoiceApplicationInboxRequestCommand(
    string RequestNumber,
    ServiceType ServiceType,
    RequestProcessType ProcessType,
    bool IsEventHeldOnSeparateDays,
    bool IsDateChanged,
    bool IsPlaceChanged
) : IRequest;
