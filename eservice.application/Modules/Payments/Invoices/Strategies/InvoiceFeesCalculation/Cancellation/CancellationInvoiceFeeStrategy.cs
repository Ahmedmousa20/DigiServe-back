using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Cancellation;

internal sealed class CancellationInvoiceFeeStrategy : IInvoiceFeeStrategy
{
    public RequestProcessType ProcessType => RequestProcessType.CancellationRequest;

    public Task<double> CalculateAsync(InvoiceCalculationRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(request.ServicePrice.Cancellation);
    }
}
