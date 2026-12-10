namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;

public sealed class DeltaIncreaseOnlyReservationModificationPricingRule : IReservationModificationPricingRule
{
    public double CalculateAdditionalReservationCharge(int originalUnits, int modifiedUnits, double unitPrice)
    {
        var addedUnits = Math.Max(0, modifiedUnits - originalUnits);
        return addedUnits * unitPrice;
    }
}
