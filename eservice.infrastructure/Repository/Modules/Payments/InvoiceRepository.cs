using core.Entities.Payments;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Payments;

public class InvoiceRepository(ApplicationDBContext context) : GenericRepository<Invoice>(context), IInvoiceRepository
{
    public Task<Invoice?> GetByRequestIdAsync(string requestNumber, CancellationToken cancellationToken = default) =>
        context.Invoices.FirstOrDefaultAsync(x => x.FKRequestId == requestNumber, cancellationToken);

    public Task<Invoice?> GetNotPaidBillByBillNoAsync(string BillNo, CancellationToken cancellationToken = default) =>
        context.Invoices.FirstOrDefaultAsync(x => x.InvoiceNumber == BillNo && !x.IsPaid, cancellationToken);
    public Task<Invoice?> GetByBillNoAsync(string BillNo, CancellationToken cancellationToken = default) =>
        context.Invoices.FirstOrDefaultAsync(x => x.InvoiceNumber == BillNo, cancellationToken);

    public async Task<string> GetLastInvoiceNumberAsync(CancellationToken cancellationToken = default) =>
        await context.Invoices.OrderBy(x => x.InvoiceNumber).Select(x => x.InvoiceNumber).LastOrDefaultAsync(cancellationToken);

    public async Task<Invoice> GetLastInvoiceByRequestIdAsync(
        string requestId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Invoices.Where(x => x.FKRequestId == requestId)
            .OrderBy(x => x.Id)
            .LastOrDefaultAsync(cancellationToken);
}
