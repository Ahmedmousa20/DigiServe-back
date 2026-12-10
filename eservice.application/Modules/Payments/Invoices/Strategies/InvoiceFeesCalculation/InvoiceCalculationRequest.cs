using core.Entities.Payments;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;

public sealed class InvoiceCalculationRequest
{
    public required string RequestNumber { get; init; }
    public required ServiceType ServiceType { get; init; }
    public required RequestProcessType ProcessType { get; init; }
    public required ServicePrice ServicePrice { get; init; }

    public bool IsEventHeldOnSeparateDays { get; set; }
    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }

    public DateTime? IssueDateGregorian { get; set; }
    public DateTime? DueDateGregorian { get; set; }
}
