using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;

internal sealed class InvoiceFeeStrategyFactory(IEnumerable<IInvoiceFeeStrategy> strategies)
    : IInvoiceFeeStrategyFactory
{
    private readonly IReadOnlyDictionary<RequestProcessType, IInvoiceFeeStrategy> _strategies = strategies.ToDictionary(
        x => x.ProcessType
    );

    public IInvoiceFeeStrategy Get(RequestProcessType processType)
    {
        if (_strategies.TryGetValue(processType, out var strategy))
            return strategy;

        throw new NotSupportedException($"No invoice fee strategy registered for process type '{processType}'.");
    }
}
