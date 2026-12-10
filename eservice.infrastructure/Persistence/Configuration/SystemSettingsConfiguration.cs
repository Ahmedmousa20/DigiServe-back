using core.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static core.Enum.Enum;

namespace infra.Persistence.Configuration;

public class SystemSettingsConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.HasData(
            //new SystemSetting()
            //{
            //    Id = 1,
            //    NameAr = "الفترة الزمنية المسموح بها قبل تعديل فعالية ورشه العمل",
            //    NameEn = "The time period allowed before modifying the effectiveness of the workshop",
            //    Value = 7,
            //    TypeId = 1,
            //    Key = "START_MODIFICATION_PERIOD",

            //},
            //new SystemSetting()
            //{
            //    Id = 2,
            //    NameAr = "الفترة الزمنية المسموح بها قبل تعديل فعالية توعوية ",
            //    NameEn = "The time period allowed before modifying the effectiveness of the informative",
            //    Value = 7,
            //    TypeId = 3,
            //    Key = "START_MODIFICATION_PERIOD",
            //},
            new SystemSetting()
            {
                Id = 3,
                NameAr = "الفترة الزمنية المسموح بها قبل إعادة إرسال كود التحقق",
                NameEn = "The time period allowed before resend OTP.",
                Value = 60,
                Key = "RESEND_OTP_PERIOD",
            },
            // Gathering
            new SystemSetting()
            {
                Id = 4,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Gathering,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 5,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Gathering,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Workshop
            new SystemSetting()
            {
                Id = 6,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Workshop,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 7,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Workshop,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Internship
            new SystemSetting()
            {
                Id = 8,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Internship,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 9,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Internship,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Lecture
            new SystemSetting()
            {
                Id = 10,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Lecture,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            // Informative
            new SystemSetting()
            {
                Id = 12,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Informative,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 13,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Informative,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Commercial
            new SystemSetting()
            {
                Id = 14,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Commercial,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 15,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Commercial,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Consumptive
            new SystemSetting()
            {
                Id = 16,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Consumptive,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 17,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Consumptive,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Employment
            new SystemSetting()
            {
                Id = 18,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Employment,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 19,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Employment,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Charitable
            new SystemSetting()
            {
                Id = 20,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Charitable,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 21,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Charitable,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Conference
            new SystemSetting()
            {
                Id = 22,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Conference,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 23,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Conference,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // AccompanyingCommercial
            new SystemSetting()
            {
                Id = 24,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.AccompanyingCommercial,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 25,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.AccompanyingCommercial,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Forum
            new SystemSetting()
            {
                Id = 26,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Forum,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 27,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Forum,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // Seminar
            new SystemSetting()
            {
                Id = 28,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.Seminar,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 29,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.Seminar,
                Key = "EVENT_CONTINUE_DAYS",
            },
            // AccompanyingConsumptive
            new SystemSetting()
            {
                Id = 30,
                NameAr = "عدد الايام المسموح بها قبل التقديم",
                NameEn = "Number Days Available Before Apply",
                Value = 7,
                TypeId = (int)ServiceType.AccompanyingConsumptive,
                Key = "AVAILABLE_DAYS_BEFORE_APPLY",
            },
            new SystemSetting()
            {
                Id = 31,
                NameAr = "عدد أيام استمرار الفعاليه",
                NameEn = "Number Days Event Continue",
                Value = 7,
                TypeId = (int)ServiceType.AccompanyingConsumptive,
                Key = "EVENT_CONTINUE_DAYS",
            }
        );
    }
}
