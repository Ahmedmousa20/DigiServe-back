using Core.Entities.Admin.Lookup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder
            .HasMany(c => c.Regions)
            .WithOne()
            .HasForeignKey(r => r.FkCountryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasMany(c => c.Cities)
            .WithOne()
            .HasForeignKey(r => r.FkCountryId)
            .OnDelete(DeleteBehavior.Restrict);
        #region  Seeding

        builder.HasData(
            new Country
            {
                Id = 1,
                CountryKey = "KSA",
                Name = "Saudi Arabia",
                NameAr = "السعودية",
                CreationDate = default,
                IsActive = true,
            }
        );
        #endregion
    }
}
