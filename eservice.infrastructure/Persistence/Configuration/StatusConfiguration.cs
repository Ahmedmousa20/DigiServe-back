using Core.Entities.Admin.Lookup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class StatusConfiguration : IEntityTypeConfiguration<Status>
{
    public void Configure(EntityTypeBuilder<Status> builder)
    {
        #region Seeding
        //Seeding
        builder.HasData(
            new Status
            {
                Id = 1,
                NameAr = "مسودة",
                Name = "Draft",
                CreationDate = default,
                IsActive = true,
            },
            new Status
            {
                Id = 2,
                NameAr = "قيد الدراسة",
                Name = "Under Processing",
                IsActive = true,
            },
            new Status
            {
                Id = 3,
                NameAr = "بانتظار استكمال المتطلبات",
                Name = "Pending completion of requirements",
                IsActive = true,
            },
            new Status
            {
                Id = 4,
                NameAr = "بانتظار سداد الفاتورة",
                Name = "Pending invoice payment",
                IsActive = true,
            },
            new Status
            {
                Id = 5,
                NameAr = "تم إصدار الترخيص",
                Name = "License issued",
                IsActive = true,
            },
            new Status
            {
                Id = 6,
                NameAr = "طلب مغلق لانتهاء فاتورة السداد",
                Name = "Request closed – payment invoice expired",
                IsActive = true,
            },
            new Status
            {
                Id = 7,
                NameAr = "طلب مرفوض",
                Name = "Request Rejected",
                IsActive = true,
            },
            new Status
            {
                Id = 8,
                NameAr = "بانتظار ارفاق موافقة الدفاع المدني أو شهادة السلامة والوقاية من الحريق",
                Name = "Pending attachment of Civil Defense license",
                IsActive = true,
            },
            new Status
            {
                Id = 9,
                NameAr = "بانتظار انتقاء الطلب",
                Name = "Pending request selection",
                IsActive = true,
            },
            new Status
            {
                Id = 10,
                NameAr = "بانتظار قرار مسؤول التراخيص",
                Name = "Awaiting responsible decision",
                IsActive = true,
            },
            new Status
            {
                Id = 11,
                NameAr = "بانتظار قرار المدير",
                Name = "Awaiting Manager decision",
                IsActive = true,
            },
            new Status
            {
                Id = 12,
                NameAr = "بانتظار قرار المدير العام",
                Name = "Awaiting General Manager decision",
                IsActive = true,
            },
            new Status
            {
                Id = 13,
                NameAr = "معاد بعد استكمال المتطلبات",
                Name = "Returned after completing requirements",
                IsActive = true,
            },
            new Status
            {
                Id = 14,
                NameAr = "اعادة الطلب لمسؤول التراخيص",
                Name = "Awaiting modification",
                IsActive = true,
            },
            new Status
            {
                Id = 15,
                NameAr = "معاد بعد التعديل",
                Name = "Returned after modification",
                IsActive = true,
            },
            new Status
            {
                Id = 16,
                NameAr = "بانتظار الاعتماد",
                Name = "Waiting for linked",
                IsActive = true,
            },
            new Status
            {
                Id = 17,
                NameAr = "حساب مرتبط",
                Name = "Linked Account",
                IsActive = true,
            },
            new Status
            {
                Id = 18,
                NameAr = "حساب ملغي",
                Name = "Canceled Account",
                IsActive = true,
            },
            new Status
            {
                Id = 19,
                NameAr = "طلب ملغي",
                Name = "Canceled Request",
                IsActive = true,
            },
            new()
            {
                Id = 20,
                NameAr = "مسودة",
                Name = "Draft",
                IsActive = true,
            },
            new()
            {
                Id = 21,
                NameAr = "بانتظار تعديلات مقدم الطلب",
                Name = "Awaiting For Applicant Edit After Return",
                IsActive = true,
            },
            new()
            {
                Id = 22,
                NameAr = "AwaitingForInvoicePayment",
                Name = "بانتظار دفع الفاتورة",
                IsActive = true,
            },
            new()
            {
                Id = 23,
                NameAr = "تمت المواقة",
                Name = "Approved",
                IsActive = true,
            },
            new()
            {
                Id = 24,
                NameAr = "مرفوض",
                Name = "Rejected",
                IsActive = true,
            },
            new()
            {
                Id = 25,
                NameAr = "تم الدفع",
                Name = "Paid",
                IsActive = true,
            },
            new()
            {
                Id = 26,
                NameAr = "إعادة الطلب لمسؤول التراخيص",
                Name = "Returned for modification to the licensing employee ",
                IsActive = true,
            },
            new()
            {
                Id = 27,
                NameAr = "بإنتظار مراجعة اشتراطات الدفاع المدني",
                Name = "Waiting for review the civil defense requirements.",
                IsActive = true,
            },
            new()
            {
                Id = 28,
                NameAr = "معاد للمنظم لتصحيح اشتراطات الدفاع المدني",
                Name = "Returned to the organizer to correct the civil defense requirements",
                IsActive = true,
            },
            new()
            {
                Id = 29,
                NameAr = "معاد بعد تصحيح المقدم لاشتراطات الدفاع المدني ",
                Name = "Returned after applicant correct the civil defense requirements",
                IsActive = true,
            },
            new()
            {
                Id = 30,
                NameAr = "تم التصديق",
                Name = "Certified",
                IsActive = true,
            },
            new()
            {
                Id = 31,
                Name = "Returned for modification to o the licensing manager",
                NameAr = "إعادة الطلب لمدير التراخيص",
                IsActive = true,
            }
        );

        #endregion
    }
}
