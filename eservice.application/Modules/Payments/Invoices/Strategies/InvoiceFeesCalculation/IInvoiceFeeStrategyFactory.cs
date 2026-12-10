using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;

public interface IInvoiceFeeStrategyFactory
{
    IInvoiceFeeStrategy Get(RequestProcessType processType);
}
