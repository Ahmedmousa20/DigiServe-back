using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification.Consumptive;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.New.Consumptive;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Providers;

public interface IConsumptiveInvoiceDataProvider
{
    Task<ConsumptiveNewReservationSnapshot> GetNewReservationSnapshotAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );

    Task<ConsumptiveModificationSnapshot?> GetModificationSnapshotAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
