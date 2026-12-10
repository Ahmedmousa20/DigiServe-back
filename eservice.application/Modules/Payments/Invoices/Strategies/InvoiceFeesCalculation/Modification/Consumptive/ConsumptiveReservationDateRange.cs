namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification.Consumptive;

public sealed class ConsumptiveReservationDateRange
{
    public required DateTime IssueDateGregorian { get; init; }
    public required DateTime DueDateGregorian { get; init; }
}
