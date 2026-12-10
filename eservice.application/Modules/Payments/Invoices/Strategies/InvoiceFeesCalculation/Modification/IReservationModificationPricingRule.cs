namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;

public interface IReservationModificationPricingRule
{
    double CalculateAdditionalReservationCharge(int originalUnits, int modifiedUnits, double unitPrice);
}
