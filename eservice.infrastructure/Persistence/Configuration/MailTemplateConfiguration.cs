using Core.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class MailTemplateConfiguration : IEntityTypeConfiguration<MailTemplate>
{
    public void Configure(EntityTypeBuilder<MailTemplate> builder)
    {
        builder.HasData(
            //new MailTemplate
            //{
            //    Id = 1,
            //    Address = "Default Notification Template",
            //    AddressAr = "قالب الإشعار الافتراضي",
            //    FkMessageTypeId = 1,
            //    Description = "Template for system notifications is @param1",
            //    DescriptionAr = "قالب لإشعارات النظام هو" +
            //    " @param1",
            //    IsActive = true,
            //},
            //new MailTemplate
            //{
            //    Id = 2,
            //    Address = "Reminder Template",
            //    AddressAr = "قالب التذكير",
            //    FkMessageTypeId = 2,
            //    Description = "Template for reminders. Message: @param1, Date: @param2",
            //    DescriptionAr = "قالب للتذكيرات. الرسالة:" +
            //    " @param1، التاريخ:" +
            //    " @param2",
            //    IsActive = true,
            //},
            new MailTemplate
            {
                Id = 3,
                Address = "Event Template",
                AddressAr = "قالب الفعالية",
                FkMessageTypeId = 3,
                Description = "Event: @EVENT_NAME will be held on @EVENT_LOCATION at @EVENT_DATE",
                DescriptionAr =
                    "الفعالية: @EVENT_NAME ستقام في " + "@EVENT_LOCATION الساعة" + " @EVENT_DATE",
                IsActive = true,
            },
            //new MailTemplate
            //{
            //    Id = 4,
            //    Address = "Warning Template",
            //    AddressAr = "قالب التحذير",
            //    FkMessageTypeId = 4,
            //    Description = "Warning: @param1 occurred at @param2",
            //    DescriptionAr = "تحذير:" +
            //    " @param1 حدث في" +
            //    " @param2",
            //    IsActive = true,
            //},
            new MailTemplate
            {
                Id = 5,
                Address = "Change Password Template",
                AddressAr = "قالب تغيير كلمة المرور",
                FkMessageTypeId = 5,
                Description =
                    "Hello @USER_NAME, You have requested to reset your account password. Please click the button below to reset your password. This link is valid for 4 Minutes only.",
                DescriptionAr =
                    "مرحبًا @USER_NAME، لقد طلبت إعادة تعيين كلمة المرور الخاصة بحسابك. الرجاء الضغط على الزر أدناه لإعادة تعيين كلمة المرور. هذا الرابط صالح لمدة 4 دقائق فقط.",
                IsActive = true,
            },
            new MailTemplate
            {
                Id = 6,
                Address = "Job Application Template",
                AddressAr = "قالب التوظيف",
                FkMessageTypeId = 6,
                Description =
                    "Dear customer, we would like to inform you that a new job has been added called: @JOB_NAME ",
                DescriptionAr =
                    "عزيزي العميل، نود إبلاغك بأنه تمت إضافة وظيفة جديدة بعنوان: @JOB_NAME",
                IsActive = true,
            },
            new MailTemplate
            {
                Id = 7,
                Address = "Electronic Services Template",
                AddressAr = "قالب الخدمات الإلكترونية",
                FkMessageTypeId = 7,
                Description =
                    "Dear customer, we would like to inform you that a new job has been added called: @SERVICE_NAME, This service provides @SERVICE_DESCRIPTION ",
                DescriptionAr =
                    "عزيزي العميل، نود إبلاغك بأنه تمت إضافة خدمة جديدة بعنوان: @SERVICE_NAME، وتوفر هذه الخدمة @SERVICE_DESCRIPTION",
                IsActive = true,
            },
            //new MailTemplate
            //{
            //    Id = 8,
            //    Address = "Usage Policy Template",
            //    AddressAr = "قالب سياسة الاستخدام",
            //    FkMessageTypeId = 8,
            //    Description = "Usage policy update:" +
            //    " @param1. Effective from" +
            //    " @param2",
            //    DescriptionAr = "تحديث سياسة الاستخدام: @param1. يسري اعتباراً من @param2",
            //    IsActive = true,
            //}
            new MailTemplate
            {
                Id = 9,
                Address = "News Template",
                AddressAr = "قالب الأخبار",
                FkMessageTypeId = 9,
                Description =
                    "Latest News: '@NEWS_TITLE' has been published. Read more at @NEWS_LINK on @NEWS_DATE.",
                DescriptionAr =
                    "آخر الأخبار: '@NEWS_TITLE' تم نشره. لمعرفة المزيد، تفضل بزيارة @NEWS_LINK بتاريخ @NEWS_DATE.",
                IsActive = true,
            },
            new MailTemplate
            {
                Id = 10,
                Address = "Send Password Template",
                AddressAr = "قالب ارسال كلمة المرور",
                FkMessageTypeId = 10,
                Description =
                    "Hello @USER_NAME, here are your login details (password) to access the system. You can now log in.",
                DescriptionAr =
                    "مرحبًا @USER_NAME، هذه هي بيانات الدخول الخاصة بك (كلمة المرور) لاستخدام النظام. يمكنك تسجيل الدخول .",
                IsActive = true,
            }
        );
    }
}
