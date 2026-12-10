namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;

public interface IReservationPeriodCalculator
{
    int CalculateUnits(double totalDays);
}
