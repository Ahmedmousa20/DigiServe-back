using core.Entities.Services.Exhibition.Informatives.Modification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class InformativeModificationConfiguration : IEntityTypeConfiguration<InformativeModification>
{
    public void Configure(EntityTypeBuilder<InformativeModification> builder)
    {
        builder.ToTable(
            "InformativeModification",
            "Exhibition",
            tb =>
            {
                tb.HasTrigger("TR_InformativeModification_Audit_I");
                tb.HasTrigger("TR_InformativeModification_Audit_U");
                tb.HasTrigger("TR_InformativeModification_Audit_D");
                tb.UseSqlOutputClause(false); // ✅ IMPORTANT
            }
        );

        // Company
        builder
            .HasOne(x => x.LinkedAccount)
            .WithMany()
            .HasForeignKey(x => x.FKLinkedAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
