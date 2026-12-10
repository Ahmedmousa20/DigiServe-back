using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification.Consumptive;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.New.Consumptive;

public sealed class ConsumptiveNewReservationSnapshot
{
    public bool IsEventHeldOnSeparateDays { get; init; }

    /// <summary>
    /// Separate reservation days, used when the event is held on separate days.
    /// </summary>
    public required IReadOnlyList<ConsumptiveReservationDateRange> Dates { get; init; }

    /// <summary>
    /// Single continuous reservation range used when the event is not held on separate days.
    /// </summary>
    public DateTime? IssueDateGregorian { get; init; }
    public DateTime? DueDateGregorian { get; init; }
}
