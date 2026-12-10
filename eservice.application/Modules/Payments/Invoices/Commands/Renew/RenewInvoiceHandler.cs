using core.Entities.Payments;
using core.Extensions;
using core.Models.Payments;
using Core.Exceptions;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Payments;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.CronJobs.Accounts.PersistInvoiceForLinkedAccount;
using services.CronJobs.ApplicationInboxRequests.Jobs.GuaranteeInvoiceForLinkedAccount;
using services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Commands.Renew;

internal sealed class RenewInvoiceHandler(
    ExpiredInvoiceFinder expiredInvoiceFinder,
    IInvoiceRepository invoiceRepository,
    IStatusRepository statusRepository,
    IUnitOfWork unitOfWork,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<RenewInvoiceCommand, InvoiceDetailsModel>
{
    public async Task<InvoiceDetailsModel> Handle(RenewInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice =
            await invoiceRepository.FindByConditionAsync(x => x.Id == request.InvoiceId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.NotFound);

        // نفس تحقق شاشة البحث: الطلب مغلق لانتهاء فاتورة السداد، وهذه أحدث فاتورة له وغير مدفوعة
        var expired = await expiredInvoiceFinder.FindAsync(
            ExpiredInvoiceSearchBy.InvoiceNumber,
            invoice.InvoiceNumber,
            cancellationToken
        );

        if (expired is null || expired.Invoice.Id != invoice.Id)
            throw new BusinessValidationException(ErrorMessages.INVOICE_NOT_VALID_FOR_RENEWAL);

        // نفس بيانات الفاتورة المنتهية برقم وحساب وتاريخ انقضاء جديد
        var lastInvoiceNumber = await invoiceRepository.GetLastInvoiceNumberAsync(cancellationToken);
        var newInvoice = new Invoice
        {
            FKRequestId = invoice.FKRequestId,
            ServiceType = invoice.ServiceType,
            Amount = invoice.Amount,
            AmountDue = invoice.AmountDue,
            DueDate = invoice.DueDate,
            FkBankId = invoice.FkBankId,
            Note = invoice.Note,
            IsPaid = false,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            InvoiceAccount = string.Concat(Guid.NewGuid().ToString().Take(15)),
            InvoiceNumber = InvoiceNumberGenerator.GenerateNextInvoiceNumber(lastInvoiceNumber),
        };

        await invoiceRepository.AddAsync(newInvoice, cancellationToken);

        // الطلب يعود إلى "بانتظار دفع الفاتورة" كما عند إصدار أي فاتورة
        var pendingInvoicePayment = await statusRepository.FindByConditionAsync(
            x => x.Id == (int)ApplicationRequestStatus.PendingInvoicePayment,
            cancellationToken
        );

        if (expired.LinkedAccount is not null)
        {
            expired.LinkedAccount.StatusId = pendingInvoicePayment.Id;
        }
        else
        {
            expired.Inbox!.FKStatusId = pendingInvoicePayment.Id;
            expired.Inbox.StatusNameEn = pendingInvoicePayment.Name;
            expired.Inbox.StatusNameAr = pendingInvoicePayment.NameAr;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region cronjob
        // تسجيل الفاتورة الجديدة لدى سداد بنفس الـ jobs المستخدمة عند إصدار الفاتورة لأول مرة
        if (expired.LinkedAccount is not null)
            await GuaranteeInvoiceFromSaddadForLinkedAccountJob.StartTrigger(
                schedulerFactory,
                new() { InvoiceId = newInvoice.Id, LinkedAccoountId = expired.LinkedAccount.Id }
            );
        else
            await GuaranteeInvoiceFromSaddadForApplicationInboxRequestJob.StartTrigger(
                schedulerFactory,
                new() { InvoiceId = newInvoice.Id, ApplicationInboxRequestId = expired.Inbox!.Id }
            );
        #endregion

        return InvoiceDetailsModel.From(newInvoice, expired.RequestNumber);
    }
}
