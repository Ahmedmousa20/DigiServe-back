using core.Entities.Payments;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Payments;

public interface IInvoiceRepository : IGenericRepository<Invoice>
{
    Task<Invoice?> GetByRequestIdAsync(string requestNumber, CancellationToken cancellationToken = default);
    Task<Invoice?> GetNotPaidBillByBillNoAsync(string BillNo, CancellationToken cancellationToken = default);
    Task<Invoice?> GetByBillNoAsync(string BillNo, CancellationToken cancellationToken = default);

    Task<string> GetLastInvoiceNumberAsync(CancellationToken cancellationToken = default);
    Task<Invoice> GetLastInvoiceByRequestIdAsync(string requestId, CancellationToken cancellationToken = default);
}
