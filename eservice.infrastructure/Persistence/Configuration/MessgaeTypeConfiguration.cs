using Core.Entities.Admin.Lookup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class MessgaeTypeConfiguration : IEntityTypeConfiguration<MessageType>
{
    public void Configure(EntityTypeBuilder<MessageType> builder)
    {
        builder.HasData(
            new MessageType
            {
                Id = 1,
                MessageTypeE = "Media center",
                MessageTypeAr = " المركز الإعلامي ",
                MessageCode = "NOTIF",
                IsActive = true,
            },
            new MessageType
            {
                Id = 2,
                MessageTypeE = "  Mail and subscriptions ",
                MessageTypeAr = " البريد والاشتراكات",
                MessageCode = "REM",
                IsActive = true,
            },
            new MessageType
            {
                Id = 3,
                MessageTypeE = "Event",
                MessageTypeAr = "الفعالية ",
                MessageCode = "WARN",
                IsActive = true,
            },
            new MessageType
            {
                Id = 4,
                MessageTypeE = " Support and help center ",
                MessageTypeAr = "مركز الدعم والمساعدة ",
                MessageCode = "WARN2",
                IsActive = true,
            },
            new MessageType
            {
                Id = 5,
                MessageTypeE = "Change Password",
                MessageTypeAr = "تغيير الباسورد",
                MessageCode = "WARN3",
                IsActive = true,
            },
            new MessageType
            {
                Id = 6,
                MessageTypeE = "Jobs",
                MessageTypeAr = "التوظيف",
                MessageCode = "WARN4",
                IsActive = true,
            },
            new MessageType
            {
                Id = 7,
                MessageTypeE = "Electronic services",
                MessageTypeAr = "الخدمات الالكترونية",
                MessageCode = "WARN5",
                IsActive = true,
            },
            new MessageType
            {
                Id = 8,
                MessageTypeE = "Usage policy",
                MessageTypeAr = "سياسة الاستخدام",
                MessageCode = "WARN6",
                IsActive = true,
            },
            new MessageType
            {
                Id = 9,
                MessageTypeE = "News",
                MessageTypeAr = "الاخبار ",
                MessageCode = "WARN9",
                IsActive = true,
            },
            new MessageType
            {
                Id = 10,
                MessageTypeE = "Send password",
                MessageTypeAr = "ارسال كلمة المرور",
                MessageCode = "WARN7",
                IsActive = true,
            }
        );
    }
}
