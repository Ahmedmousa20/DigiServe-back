namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;

public interface IModificationFeeContextResolver
{
    Task<ModificationFeeContext> ResolveAsync(InvoiceCalculationRequest request, CancellationToken cancellationToken);
}
