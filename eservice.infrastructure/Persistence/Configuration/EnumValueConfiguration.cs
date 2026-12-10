using Core.Entities.Admin.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class EnumValueConfiguration : IEntityTypeConfiguration<EnumValue>
{
    public void Configure(EntityTypeBuilder<EnumValue> builder)
    {
        builder.HasOne(x => x.CreationUser)
            .WithMany()
            .HasForeignKey(x => x.CreationUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LastUpdateUser)
            .WithMany()
            .HasForeignKey(x => x.LastUpdateUserId)
            .OnDelete(DeleteBehavior.Restrict);
        #region Seeding

        builder.HasData(
            new EnumValue
            {
                Id = 1,
                NameAr = "ذكر",
                Name = "Male",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 1,
            },
            new EnumValue
            {
                Id = 2,
                NameAr = "انثى",
                Name = "Female",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 1,
            },
            new EnumValue
            {
                Id = 3,
                NameAr = "اعزب",
                Name = "Single",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 2,
            },
            new EnumValue
            {
                Id = 4,
                NameAr = "متزوج",
                Name = "Married ",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 2,
            },
            new EnumValue
            {
                Id = 5,
                NameAr = "الشروط و الأحكام",
                Name = "Terms And Condition",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 6,
                NameAr = "تواصل معنا",
                Name = "Contact Us",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 7,
                NameAr = "أجوبتنا",
                Name = "FAQs",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 8,
                NameAr = "جدول الفعاليات",
                Name = "Events Schedule",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 9,
                NameAr = "التوظيف",
                Name = "Recruitment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 10,
                NameAr = "الوظائف الشاغرة",
                Name = "Career Opportunities",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 11,
                NameAr = "الأخبار",
                Name = "News",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 12,
                NameAr = "سياسة الخصوصية",
                Name = "Privacy Policy",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 3,
            },
            new EnumValue
            {
                Id = 13,
                NameAr = "وجدت الصفحة مفيدة وواضحة",
                Name = "Found Page Helpful And Clear",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 4,
            },
            new EnumValue
            {
                Id = 14,
                NameAr = "تمكنت من الوصول للمعلومات بسهولة",
                Name = "Easy Access To Info",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 4,
            },
            new EnumValue
            {
                Id = 15,
                NameAr = "تصفح الصفحة مريح وسهل",
                Name = "Browsing the page is comfortable and easy",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 4,
            },
            new EnumValue
            {
                Id = 16,
                NameAr = "صياغة المحتوى متقن في هذه الصفحة",
                Name = "The content is consistent on this page",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 4,
            },
            new EnumValue
            {
                Id = 17,
                NameAr = "سبب آخر",
                Name = "Other Reason",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 4,
            },
            new EnumValue
            {
                Id = 18,
                NameAr = "المحتوى غير مفهوم",
                Name = "Content Unclear",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 5,
            },
            new EnumValue
            {
                Id = 19,
                NameAr = "لم أتمكن من إيجاد المعلومات المراد الحصول عليها",
                Name = "couldn't find the info you need",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 5,
            },
            new EnumValue
            {
                Id = 20,
                NameAr = "وجدت صعوبة في القراءة عند تصفح هذه الصفحة",
                Name = "Difficult To Read while browsing this page",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 5,
            },
            new EnumValue
            {
                Id = 21,
                NameAr = "واجهت مشكلة تقنية",
                Name = "Faced a technical  Issue",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 5,
            },
            new EnumValue
            {
                Id = 22,
                NameAr = "سبب آخر",
                Name = "Other Reason ",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 5,
            },
            new EnumValue
            {
                Id = 23,
                NameAr = "الإجابة الاولى",
                Name = "FirstAnswer",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 6,
            },
            new EnumValue
            {
                Id = 24,
                NameAr = "الإجابة الثانية",
                Name = "SecondAnswer",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 6,
            },
            new EnumValue
            {
                Id = 25,
                NameAr = "الإجابة الثالثة",
                Name = "ThirdAnswer",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 6,
            },
            new EnumValue
            {
                Id = 26,
                NameAr = "الخدمات الإلكترونية",
                Name = "Electronic Services",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 27,
                NameAr = "الترويج",
                Name = "Promotion",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 28,
                NameAr = "الاعدادات",
                Name = "Setting",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 29,
                NameAr = "المركز الإعلامي",
                Name = "Media Center",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 30,
                NameAr = "سياسة الاستخدام",
                Name = "Usage Policy",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 31,
                NameAr = "مركز الدعم والمساعدة",
                Name = "Support Center",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 32,
                NameAr = "البريد والاشتراكات",
                Name = "Mail Subscriptions",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 33,
                NameAr = "جدول الفعاليات",
                Name = "EventsSchedule",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 34,
                NameAr = "التوظيف",
                Name = "Recruitment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 7,
            },
            new EnumValue
            {
                Id = 37,
                NameAr = "فنادق",
                Name = "Hotels",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 9,
            },
            new EnumValue
            {
                Id = 38,
                NameAr = "مراكز ومعارض ومؤتمرات",
                Name = "Centers, Exhibitions and Conferences",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 9,
            },
            new EnumValue
            {
                Id = 39,
                NameAr = "صالات مناسبات",
                Name = "Event Halls",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 9,
            },
            new EnumValue
            {
                Id = 40,
                NameAr = "مراكز تجارية",
                Name = "Commercial Centers",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 9,
            },
            new EnumValue
            {
                Id = 41,
                NameAr = "غرف اجتماعات مستقلة",
                Name = "Independent Meeting Rooms",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 9,
            },
            new EnumValue
            {
                Id = 42,
                NameAr = "خيمة",
                Name = "tent",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 10,
            },
            new EnumValue
            {
                Id = 43,
                NameAr = "مكان مفتوح",
                Name = "Open Place",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 10,
            },
            new EnumValue
            {
                Id = 44,
                NameAr = "طلب جديد",
                Name = "New request",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 11,
            },
            new EnumValue
            {
                Id = 45,
                NameAr = "طلب تعديل",
                Name = "Modification request",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 11,
            },
            new EnumValue
            {
                Id = 46,
                NameAr = "طلب الغاء",
                Name = "Cancellation request",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 11,
            },
            new EnumValue
            {
                Id = 47,
                NameAr = "تم تقديم الطلب بنجاح",
                Name = "Your request has been submitted successfully",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 48,
                NameAr = "جارٍ مراجعة الطلب من قبل المختص",
                Name = "Your request is being reviewed",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 49,
                NameAr = "تمت إعادة الطلب إليك",
                Name = "The request has been returned to you",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 50,
                NameAr = "تمت إعادة الطلب لإجراء تعديلات",
                Name = "The request was returned for modifications",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 51,
                NameAr = "تم رفض الطلب",
                Name = "The request has been rejected",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 52,
                NameAr = "تم إلغاء الطلب",
                Name = "The request has been canceled",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 53,
                NameAr = "بانتظار سداد الرسوم",
                Name = "Waiting for fee payment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 54,
                NameAr = "تم إعادة تقديم الطلب",
                Name = "The request has been resubmitted",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 55,
                NameAr = "تم تحويل الطلب إلى موظف مختص",
                Name = "The request has been assigned to a specialist",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 56,
                NameAr = "تمت الموافقة على الطلب",
                Name = "The request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 57,
                NameAr = "تمت الموافقة على الطلب وبانتظار سداد الفاتورة",
                Name = "The request is approved and pending invoice payment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            //
            new EnumValue
            {
                Id = 58,
                NameAr = "تم إعادة تقديم الطلب مرة أخرى",
                Name = "The request has been resubmitted",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 59,
                NameAr = "تمت الموافقة على طلب الإلغاء",
                Name = "The cancellation request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 60,
                NameAr = "تمت الموافقة على طلب تعديل الورشة",
                Name = "The workshop modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 61,
                NameAr = "تمت الموافقة على طلب التعديل المعلوماتي",
                Name = "The information modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 62,
                NameAr = "تمت الموافقة على الطلب",
                Name = "The request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 63,
                NameAr = "تم رفض الطلب",
                Name = "The request has been rejected",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 64,
                NameAr = "تم سداد رسوم الطلب بنجاح",
                Name = "The request fees have been paid successfully",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 65,
                NameAr = "تم اعتماد الطلب بنجاح",
                Name = "The request has been approved successfully",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 66,
                NameAr = "تم استلام الطلب",
                Name = "The request has been received",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 67,
                NameAr = "جارٍ مراجعة الطلب",
                Name = "The request is under review",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 68,
                NameAr = "تم إسناد الطلب إلى موظف مختص",
                Name = "The request has been assigned to a specialist",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 69,
                NameAr = "بانتظار سداد فاتورة الطلب",
                Name = "Waiting for invoice payment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 70,
                NameAr = "تمت الموافقة على طلب التعديل التجاري",
                Name = "The commercial modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 71,
                NameAr = "رقم جواز",
                Name = "Passport Number",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 14,
            },
            new EnumValue
            {
                Id = 72,
                NameAr = "هوية وطنية",
                Name = "Residence Permit Number",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 14,
            },
            new EnumValue
            {
                Id = 73,
                NameAr = "رقم اقامة",
                Name = "National ID",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 14,
            },
            new EnumValue
            {
                Id = 74,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة الاجتماعات",
                Name = "The gathering modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 75,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة الدورة التدريبية",
                Name = "The internship modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 76,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة المحاضرة",
                Name = "The Lecture modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 77,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة الإستهلاكي",
                Name = "The Consumptive modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 82,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة المؤتمر",
                Name = "The Conference modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 83,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة ملتقي تجاري",
                Name = "The accompanying commercial request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 84,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة ملتقي إستهلاكي",
                Name = "The accompanying consumptive modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 85,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة ندوة",
                Name = "The seminar modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 86,
                NameAr = "تمت الموافقة على طلب التعديل لخدمة منتدى",
                Name = "The forum modification request has been approved",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 87,
                NameAr = "منشأه مؤقتة",
                Name = "Temporary facility",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 15,
            },
            new EnumValue
            {
                Id = 88,
                NameAr = " موافقة على الطلب من خلال الموظف او مدير التراخيص",
                Name = "The request has been approved via employee or manager",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 89,
                NameAr = "طلب تصديق على تأشيرة",
                Name = "Visa Attestation Request",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 11,
            },
            new EnumValue
            {
                Id = 90,
                NameAr = "قام مقدم الطلب بإرفاق مرفق اشتراطات الدفاع المدني",
                Name = "Applicant attached request's civil defence",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 91,
                NameAr = "تم ارفاق مرفق اشتراطات الدفاع المدني وبانتظار قرار المسؤول",
                Name = "Request's civil defence attached and waiting for employee review",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 92,
                NameAr = "تم ارجاع الطلب لتصحيح مرفق اشتراطات الدفاع المدني",
                Name = "The request have been returned for recorrect civil defence attachment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 12,
            },
            new EnumValue
            {
                Id = 93,
                NameAr = "تم ارجاع الطلب لتصحيح مرفق اشتراطات الدفاع المدني",
                Name = "The request have been returned for recorrect civil defence attachment",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 13,
            },
            new EnumValue
            {
                Id = 95,
                NameAr = "اللغة العربية",
                Name = "Arabic Language",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 16,
            },
            new EnumValue
            {
                Id = 96,
                NameAr = "اللغة الانجليزية",
                Name = "English Language",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 16,
            },
            // ملكية المنشأة (EnumMain 17); the external portal references these ids directly
            new EnumValue
            {
                Id = 97,
                NameAr = "القطاع الخاص",
                Name = "Private Sector",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 17,
            },
            new EnumValue
            {
                Id = 98,
                NameAr = "القطاع الحكومي",
                Name = "Governmental Sector",
                CreationDate = default,
                IsActive = true,
                FkEnumMainId = 17,
            }
        );
        #endregion
    }
}
