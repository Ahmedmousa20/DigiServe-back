using core.Models.Payments;
using MediatR;

namespace services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;

internal sealed class GetExpiredInvoiceHandler(ExpiredInvoiceFinder expiredInvoiceFinder)
    : IRequestHandler<GetExpiredInvoiceQuery, InvoiceDetailsModel?>
{
    public async Task<InvoiceDetailsModel?> Handle(GetExpiredInvoiceQuery request, CancellationToken cancellationToken)
    {
        var value = request.Value.Trim();

        var expired = await expiredInvoiceFinder.FindAsync(request.SearchBy, value, cancellationToken);

        if (expired is not null)
        {
            // البحث برقم فاتورة قديمة: تُعرض الفاتورة المبحوث عنها مع رقم أحدث فاتورة منتهية للطلب.
            // هذه الفاتورة لا تُمدد: التمديد لأحدث فاتورة للطلب فقط، و RenewInvoiceHandler يرفض غيرها.
            if (expired.SearchedInvoice is { } searchedInvoice && searchedInvoice.Id != expired.Invoice.Id)
            {
                var model = InvoiceDetailsModel.From(searchedInvoice, expired.RequestNumber);
                model.NewestExpiredInvoiceNumber = expired.Invoice.InvoiceNumber;
                return model;
            }

            return InvoiceDetailsModel.From(expired.Invoice, expired.RequestNumber);
        }

        // لا توجد فاتورة منتهية قابلة للتمديد: إن كان للطلب فاتورة سارية نُرجع رقمها.
        // لا تمديد هنا: RenewInvoiceHandler يرفض أي فاتورة طلبها غير مغلق لانتهاء فاتورة السداد.
        var valid = await expiredInvoiceFinder.FindValidAsync(request.SearchBy, value, cancellationToken);

        if (valid is null)
            return null;

        var validModel = InvoiceDetailsModel.From(valid.SearchedInvoice ?? valid.Invoice, valid.RequestNumber);
        validModel.ValidInvoiceNumber = valid.Invoice.InvoiceNumber;
        return validModel;
    }
}
