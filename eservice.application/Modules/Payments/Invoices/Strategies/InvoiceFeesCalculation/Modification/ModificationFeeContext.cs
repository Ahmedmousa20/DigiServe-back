namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;

public sealed class ModificationFeeContext
{
    public int OriginalPeriodUnits { get; init; }
    public int ModifiedPeriodUnits { get; init; }

    public double FixedDateModificationFee { get; init; }
    public double FixedPlaceModificationFee { get; init; }
}
