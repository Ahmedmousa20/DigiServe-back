namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification.Consumptive;

public sealed class ConsumptiveModificationSnapshot
{
    public bool IsDateChanged { get; init; }
    public bool IsPlaceChanged { get; init; }

    /// <summary>
    /// The original request and the modification each carry their own flag: a modification can switch
    /// between separate days and a continuous period, so each side's days must be counted its own way.
    /// </summary>
    public bool OriginalIsEventHeldOnSeparateDays { get; init; }
    public bool ModifiedIsEventHeldOnSeparateDays { get; init; }

    public required IReadOnlyList<ConsumptiveReservationDateRange> OriginalDates { get; init; }
    public required IReadOnlyList<ConsumptiveReservationDateRange> ModifiedDates { get; init; }

    /// <summary>
    /// Single continuous reservation range used when the event is not held on separate days.
    /// </summary>
    public DateTime? OriginalIssueDateGregorian { get; init; }
    public DateTime? OriginalDueDateGregorian { get; init; }
    public DateTime? ModifiedIssueDateGregorian { get; init; }
    public DateTime? ModifiedDueDateGregorian { get; init; }
}
