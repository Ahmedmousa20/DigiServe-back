using Core.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("AspNetUserProfiles");
        builder.HasKey(p => p.Id);

        builder
            .HasOne(p => p.User)
            .WithOne(u => u.Profile)
            .HasForeignKey<UserProfile>(p => p.FkUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(u => u.LinkedAccounts)
            .WithOne(l => l.UserProfile)
            .HasForeignKey(l => l.UserProfileId)
            .IsRequired(false);

        builder
            .HasOne(r => r.Job)
            .WithMany(d => d.ProfileForJobs)
            .HasForeignKey(r => r.FkJobId)
            .OnDelete(DeleteBehavior.Restrict);

        // العلاقة الثانية: Destination
        builder
            .HasOne(r => r.Department)
            .WithMany(d => d.ProfileForDepartments)
            .HasForeignKey(r => r.FkDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.Nationality)
            .WithMany()
            .HasForeignKey(p => p.NationalityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.City).WithMany().HasForeignKey(p => p.FkCityId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(p => p.EducationLevel)
            .WithMany()
            .HasForeignKey(p => p.EducationLevelId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Gender).WithMany().HasForeignKey(p => p.FkGenderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.City).WithMany().HasForeignKey(p => p.FkCityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Region).WithMany().HasForeignKey(p => p.RegionId).OnDelete(DeleteBehavior.Restrict);

        #region  Seeding

        builder.HasData(
            new UserProfile
            {
                Id = 1,
                CreationDate = default,
                NationalId = "1287652987",
                PassportNumber = "a5656776",
                Address = "شارع العليا",
                Email = "admin@admin.com",
                PhoneNumber = "0533111111",
                Phone = "0533111111",
                FullNameAr = "مدير النظام",
                FullNameEn = "System Admin",
                FkGenderId = 1,
                FkUserId = "c424a101-51fa-42df-a688-f3d985d4a667",
            },
            new UserProfile
            {
                Id = 2,
                CreationDate = default,
                NationalId = "1287652987",
                PassportNumber = "a5656776",
                Address = "شارع العليا",
                Email = "subadmin@subadmin.com",
                PhoneNumber = "0533111111",
                Phone = "0533111111",
                FullNameAr = "مدير فرعي النظام",
                FullNameEn = "Sub System Admin",
                FkGenderId = 1,
                FkUserId = "ae3f41cc-a773-4665-bbfd-441c378c6ac8",
            },
            new UserProfile
            {
                Id = 3,
                CreationDate = default,
                NationalId = "1287652987",
                PassportNumber = "a5656776",
                Address = "شارع العليا",
                Email = "Applicant@Applicant.com",
                PhoneNumber = "0533111111",
                Phone = "0533111111",
                FullNameAr = "مدير الطلب",
                FullNameEn = "System Admin",
                FkGenderId = 1,
                FkUserId = "A48FA24C-82DE-48D6-8318-6FD891EE9320",
            },
            new UserProfile
            {
                Id = 4,
                CreationDate = default,
                NationalId = "1287652987",
                PassportNumber = "a5656776",
                Address = "شارع العليا",
                Email = "emplic@emplic.com",
                PhoneNumber = "0533111111",
                Phone = "0533111111",
                FullNameAr = "موظف التراخيص",
                FullNameEn = "Employee License",
                FkGenderId = 1,
                FkUserId = "28cc28dd-1211-41d6-b64b-38de77e1f200",
            },
            new UserProfile
            {
                Id = 5,
                CreationDate = default,
                NationalId = "1287652987",
                PassportNumber = "a5656776",
                Address = "شارع العليا",
                Email = "emplic@emplic.com",
                PhoneNumber = "0533111111",
                Phone = "0533111111",
                FullNameAr = "مدير ادارة التراخيص",
                FullNameEn = "Manager License",
                FkGenderId = 1,
                FkUserId = "ab871aba-8c80-4bc0-a909-7af4e3e9294a",
            }
        );
        #endregion
    }
}
