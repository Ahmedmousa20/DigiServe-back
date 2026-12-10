using core.Entities.services;
using static core.Enum.Enum;

namespace services.Templates;

public class SMSTemplates
{
    public Task<string> GenerateApplicantSMSContentAsync(ApplicationInboxRequest inbox, bool feesPaid = false)
    {
        if (feesPaid)
        {
            return Task.FromResult($"عميلنا العزيز، ونود أن نحيطكم علمُا بنجاح عملية تسديد المقابل المالي للطلب رقم {inbox.ApplicationNumber}.");
        }
        var content = (ApplicationRequestStatus)inbox.FKStatusId switch
        {
            ApplicationRequestStatus.LicenseIssued =>
                $"عميلنا العزيز، لقد تم قبول طلبكم رقم {inbox.ApplicationNumber}",

            ApplicationRequestStatus.RequestRejected =>
                $"عميلنا العزيز، نعتذر لكم عن قبول طلبكم رقم {inbox.ApplicationNumber}",

            ApplicationRequestStatus.PendingRequestSelection =>
                $"عميلنا العزيز، لقد تم إنشاء طلبكم رقم {inbox.ApplicationNumber} بنجاح.",

            ApplicationRequestStatus.PendingInvoicePayment =>
               $"عميلنا العزيز، نود أن نحيطكم علمًا بضرورة دفع رسوم الطلب رقم {inbox.ApplicationNumber}.",
            _ => string.Empty
        };

        return Task.FromResult(content);
    }
    public Task<string> GenerateInternalSMSContentAsync(ApplicationInboxRequest inbox)
    {
        var content = (ApplicationRequestStatus)inbox.FKStatusId switch
        {
            ApplicationRequestStatus.ReturnedForModification =>
                $"عميلنا العزيز، نود أن نحيطكم علمًا بأنه تم إعادة الطلب رقم {inbox.ApplicationNumber} للتعديل.",
            _ => string.Empty
        };

        return Task.FromResult(content);
    }
    public async Task<string> GenerateHeadquarterSMSContentAsync(
        ApplicationInboxRequest inbox,
        CancellationToken cancellationToken = default
    )
    {
        var content = (ApplicationStatusEnum)inbox.FKStatusId switch
        {
            ApplicationStatusEnum.PendingRequestSelection =>
                $"شريكنا العزيز لديكم طلب استضافة جديد, رقم الطلب: {inbox.ApplicationNumber}",
        };

        return content;
    }
}
