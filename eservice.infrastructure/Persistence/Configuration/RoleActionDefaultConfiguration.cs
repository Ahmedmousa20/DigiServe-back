using Core.Entities.Admin.Lookup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class RoleActionDefaultConfiguration : IEntityTypeConfiguration<RoleActionDefault>
{
    public void Configure(EntityTypeBuilder<RoleActionDefault> builder)
    {
        builder.HasData(
            #region Admin
            new RoleActionDefault
            {
                Id = 1,
                FkRoleId = "ef8801e0-01f7-4359-bf2f-3548ef500298",
                FkDefaultActionId = 1,
                CreationDate = default,
            },
            new RoleActionDefault
            {
                Id = 2,
                FkRoleId = "ef8801e0-01f7-4359-bf2f-3548ef500298",
                FkDefaultActionId = 2,
                CreationDate = default,
            },
            #endregion

            #region Sub Admin
            new RoleActionDefault
            {
                Id = 3,
                FkRoleId = "6e54d9c2-2703-4802-bca2-280f021c64d2",
                FkDefaultActionId = 1,
                CreationDate = default,
            },
            new RoleActionDefault
            {
                Id = 4,
                FkRoleId = "6e54d9c2-2703-4802-bca2-280f021c64d2",
                FkDefaultActionId = 2,
                CreationDate = default,
            },
            #endregion

            #region Applicant
            new RoleActionDefault
            {
                Id = 5,
                FkRoleId = "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61",
                FkDefaultActionId = 1,
                CreationDate = default,
            },
            new RoleActionDefault
            {
                Id = 6,
                FkRoleId = "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61",
                FkDefaultActionId = 2,
                CreationDate = default,
            }
            #endregion

        );
    }
}
