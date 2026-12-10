using core.Entities.Auth;
using Core.Entities.Auth;
using Core.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        #region  Seeding

        builder.HasData(
            new ApplicationUser
            {
                Id = "c424a101-51fa-42df-a688-f3d985d4a667",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@admin.com",
                NormalizedEmail = "admin@admin.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "f72090a4-d7ba-4e26-887f-c113e0122640",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "ae3f41cc-a773-4665-bbfd-441c378c6ac8",
                UserName = "subadmin",
                NormalizedUserName = "subadmin",
                Email = "subadmin@subadmin.com",
                NormalizedEmail = "subadmin@subadmin.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "0e4c0b9d-c5c5-4da7-a64e-2b8e7a97ca14",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "A48FA24C-82DE-48D6-8318-6FD891EE9320",
                UserName = "applicant",
                NormalizedUserName = "applicant",
                Email = "applicant@applicant.com",
                NormalizedEmail = "applicant@applicant.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "3CC82B0E-8764-407D-8372-449D66B5C48D",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "28cc28dd-1211-41d6-b64b-38de77e1f200",
                UserName = "emplic",
                NormalizedUserName = "EMPLIC",
                Email = "emplic@emplic.com",
                NormalizedEmail = "emplic@emplic.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "08f406a5-d024-4671-bc78-b5ee838a02c3",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "ab871aba-8c80-4bc0-a909-7af4e3e9294a",
                UserName = "manlic",
                NormalizedUserName = "MANLIC",
                Email = "manlic@manlic.com",
                NormalizedEmail = "manlic@manlic.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "d36312b8-4a6a-4e28-b127-403d308efb1e",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "94331C63-46F5-4C9E-8D12-243AB861B278",
                UserName = "genmanlic",
                NormalizedUserName = "GENMANLIC",
                Email = "genmanlic@genmanlic.com",
                NormalizedEmail = "genmanlic@genmanlic.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "AE131CBA-891F-4C95-B713-8A8768DDE3E5",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "31CA605F-770C-423E-9E26-1FAB0F41089B",
                UserName = "empcustserv",
                NormalizedUserName = "EMPCUSTSERV",
                Email = "empcustserv@empcustserv.com",
                NormalizedEmail = "empcustserv@empcustserv.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "303510A1-A020-48CC-9792-188E0D9E124A",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "16AE87EA-3EA3-4DB4-AF00-52FFC0365181",
                UserName = "mancustserv",
                NormalizedUserName = "MANCUSTSERV",
                Email = "mancustserv@mancustserv.com",
                NormalizedEmail = "mancustserv@mancustserv.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "29EF615B-F809-4E7D-A8E2-BF3AE2EFA73F",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "A8AAE130-37B2-449B-B316-044ABBE172D9",
                UserName = "empsupport",
                NormalizedUserName = "EMPSUPPORT",
                Email = "empsupport@empsupport.com",
                NormalizedEmail = "empsupport@empsupport.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "A9654863-F921-48A9-9486-63D852014E57",
                IsActive = true,
            },
            new ApplicationUser
            {
                Id = "2E1B17B7-955F-4232-8FBC-C3269A20BD60",
                UserName = "mansupport",
                NormalizedUserName = "MANSUPPORT",
                Email = "mansupport@mansupport.com",
                NormalizedEmail = "mansupport@mansupport.com",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                SecurityStamp = "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                ConcurrencyStamp = "4D87B4D0-9597-4957-BC32-06A1454F9735",
                IsActive = true,
            }
        );
        #endregion

        builder.HasOne<UserProfile>().WithOne().HasForeignKey(typeof(UserProfile).Name, ["FkUserId"]);

        builder.HasOne<InternalUserProfile>().WithOne().HasForeignKey(typeof(InternalUserProfile).Name, ["FkUserId"]);
    }
}
