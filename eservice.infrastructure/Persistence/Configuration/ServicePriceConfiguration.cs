using core.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class ServicePriceConfiguration : IEntityTypeConfiguration<ServicePrice>
{
    public void Configure(EntityTypeBuilder<ServicePrice> builder)
    {
        builder.HasData(
            new ServicePrice[]
            {
                // ورش العمل
                new()
                {
                    Id = 2,
                    New = 500,
                    ModificatonDate = 0,
                    ModificatonLocation = 0,
                    Cancellation = 0,
                    FkServiceId = 5,
                },
                // دورة تدريبية
                new()
                {
                    Id = 3,
                    New = 500,
                    ModificatonDate = 0,
                    ModificatonLocation = 0,
                    Cancellation = 0,
                    FkServiceId = 6,
                },
                // المحاضرات
                new()
                {
                    Id = 4,
                    New = 1000,
                    ModificatonDate = 0,
                    ModificatonLocation = 0,
                    Cancellation = 0,
                    FkServiceId = 7,
                },
                // الملتقي تجاري دولي
                new()
                {
                    Id = 5,
                    New = 15000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 15,
                    Local = false,
                },
                // المؤتمر دولي
                new()
                {
                    Id = 6,
                    New = 10000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 16,
                    Local = false,
                },
                // المؤتمر محلي
                new()
                {
                    Id = 7,
                    New = 5000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 16,
                    Local = true,
                },
                // الندوات دولي
                new()
                {
                    Id = 8,
                    New = 10000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 18,
                    Local = false,
                },
                // الندوات محلي
                new()
                {
                    Id = 9,
                    New = 5000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 18,
                    Local = true,
                },
                // المنتديات دولي
                new()
                {
                    Id = 10,
                    New = 10000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 17,
                    Local = false,
                },
                // المنتديات محلي
                new()
                {
                    Id = 11,
                    New = 5000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 17,
                    Local = true,
                },
                // المعارض التعريفية
                new()
                {
                    Id = 12,
                    New = 5000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 12,
                },
                // معارض السلع الاستهلاكية اسبوع
                new()
                {
                    Id = 14,
                    New = 10000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 9,
                    NumberOfWeeks = 1,
                    WeekDurationInDays = 7,
                },
                // اجتماع
                new()
                {
                    Id = 22,
                    New = 500,
                    ModificatonDate = 0,
                    ModificatonLocation = 0,
                    Cancellation = 0,
                    FkServiceId = 4,
                },
                // معرض تجاري
                new()
                {
                    Id = 23,
                    New = 10000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 8,
                    NumberOfWeeks = 0,
                    WeekDurationInDays = 7,
                },
                // ملتقى إستهلاكي محلي
                new()
                {
                    Id = 24,
                    New = 15000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 19,
                    Local = true,
                },
                // ملتقى إستهلاكي دولي
                new()
                {
                    Id = 28,
                    New = 15000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 19,
                    Local = false,
                },
                // ملتقى تجاري محلي
                new()
                {
                    Id = 29,
                    New = 15000,
                    ModificatonDate = 1000,
                    ModificatonLocation = 1000,
                    Cancellation = 1000,
                    FkServiceId = 15,
                    Local = true,
                },
            }
        );
    }
}
