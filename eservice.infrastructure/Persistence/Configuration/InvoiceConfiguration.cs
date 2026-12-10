using core.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        // غير فريد: تمديد فاتورة منتهية ينشئ فاتورة جديدة لنفس الطلب.
        builder.HasIndex(x => x.FKRequestId).IsUnique(false);

        // رقم الفاتورة فريد دائماً (حتى للفواتير الفاشلة) حتى لا يُعاد إرسال نفس الرقم لسداد.
        builder.HasIndex(x => x.InvoiceNumber).IsUnique(true);

        //builder
        //    .Property(x => x.InvoiceNumber)
        //    .HasConversion(
        //        v => v.ToString(CultureInfo.InvariantCulture),
        //        v => int.Parse(v, CultureInfo.InvariantCulture)
        //    );
    }
}
