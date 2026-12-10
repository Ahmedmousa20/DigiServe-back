using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;

public interface IInvoiceFeeStrategy
{
    RequestProcessType ProcessType { get; }

    Task<double> CalculateAsync(InvoiceCalculationRequest request, CancellationToken cancellationToken);
}
