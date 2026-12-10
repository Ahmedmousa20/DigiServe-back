namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;

public sealed class WeeklyReservationPeriodCalculator : IReservationPeriodCalculator
{
    private readonly int _daysPerUnit;

    public WeeklyReservationPeriodCalculator(int daysPerUnit = 7)
    {
        _daysPerUnit = daysPerUnit;
    }

    public int CalculateUnits(double totalDays)
    {
        if (totalDays <= 0)
            return 0;

        return (int)Math.Ceiling(totalDays / _daysPerUnit);
    }
}
