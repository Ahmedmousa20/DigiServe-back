using Core.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        #region ApplicationRoles Seeding

        builder.HasData(
            new ApplicationRole
            {
                Id = "ef8801e0-01f7-4359-bf2f-3548ef500298",
                RoleKey = 1,
                RoleName = "Administrator",
                RoleNameAr = "مدير النظام",
                IsActive = true,
                Name = "Admin",
                NormalizedName = "ADMIN",
            },
            new ApplicationRole
            {
                Id = "6e54d9c2-2703-4802-bca2-280f021c64d2",
                RoleKey = 2,
                RoleName = "SubAdministrator",
                RoleNameAr = "مدير نظام فرعي",
                IsActive = true,
                Name = "SubAdmin",
                NormalizedName = "SUBADMIN",
            },
            new ApplicationRole
            {
                Id = "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61",
                RoleKey = 3,
                RoleName = "Applicant",
                RoleNameAr = "مقدم الطلب",
                IsActive = true,
                Name = "Applicant",
                NormalizedName = "APPLICANT",
            },
            new ApplicationRole
            {
                Id = "ab9bf00f-18fa-42a0-ac02-a65a84d4064c",
                RoleKey = 4,
                RoleName = "Employee License",
                RoleNameAr = "مسؤول التراخيص",
                IsActive = true,
                Name = "EmpLic",
                NormalizedName = "EMPLIC",
            },
            new ApplicationRole
            {
                Id = "6e5841ac-b64d-4811-8337-0994d05665d2",
                RoleKey = 5,
                RoleName = "Director of Licensing Department",
                RoleNameAr = "مدير ادارة التراخيص",
                IsActive = true,
                Name = "ManLic",
                NormalizedName = "MANLIC",
            },
            new ApplicationRole
            {
                Id = "54CC1CB4-DF10-4D5A-B089-15AE0A146765",
                RoleKey = 6,
                RoleName = "General Director of Licensing",
                RoleNameAr = "مدير عام ادارة التراخيص",
                IsActive = true,
                Name = "GenManLic",
                NormalizedName = "GENMANLIC",
            },
            new ApplicationRole
            {
                Id = "92B2CFF8-E441-4AC8-819B-AEBA9A8BF891",
                RoleKey = 7,
                RoleName = "Customer Service Employee",
                RoleNameAr = "موظف خدمة العملاء",
                IsActive = true,
                Name = "EmpCustServ",
                NormalizedName = "EMPCUSTSERV",
            },
            new ApplicationRole
            {
                Id = "FFBE752B-CEB1-42E8-BAF2-166333203F16",
                RoleKey = 8,
                RoleName = "Customer Service Manager",
                RoleNameAr = "مدير خدمة العملاء",
                IsActive = true,
                Name = "ManCustServ",
                NormalizedName = "ManCUSTSERV",
            },
            new ApplicationRole
            {
                Id = "BA25AF3B-8CF1-439D-9290-4B6AB1FF22BA",
                RoleKey = 9,
                RoleName = "Support Employee",
                RoleNameAr = "موظف الدعم الفني",
                IsActive = true,
                Name = "EmpSupport",
                NormalizedName = "EMPSUPPORT",
            },
            new ApplicationRole
            {
                Id = "65A964F8-F13C-4ECD-853E-B86C1D4D72D4",
                RoleKey = 10,
                RoleName = "Support Manager",
                RoleNameAr = "مدير الدعم الفني",
                IsActive = true,
                Name = "ManSupport",
                NormalizedName = "MANSUPPORT",
            },
            new ApplicationRole
            {
                Id = "9C966AF2-3A5C-409C-A367-8913601A45EC",
                RoleKey = 11,
                RoleName = "READ ONLY USER",
                RoleNameAr = "مستخدم قراءه فقط",
                IsActive = true,
                Name = "READONLYUSER",
                NormalizedName = "READONLYUSER",
            },
            new ApplicationRole
            {
                Id = "0120F170-3019-4298-9A81-8FAA3D57954F",
                RoleKey = 12,
                RoleName = "EXTEND INVOICES USER",
                RoleNameAr = "مستخدم تمديد الفواتير",
                IsActive = true,
                Name = "EXTENDINVOICESUSER",
                NormalizedName = "EXTENDINVOICESUSER",
            },
            new ApplicationRole
            {
                Id = "14D44E90-3641-462D-AF1F-45FAF49E8B6C",
                RoleKey = 13,
                RoleName = "UPDATE ACCOUNTS DATA USER",
                RoleNameAr = "مستخدم تحديث بيانات الحسابات",
                IsActive = true,
                Name = "UPDATEACCOUNTSDATAUSER",
                NormalizedName = "UPDATEACCOUNTSDATAUSER",
            }
        );

        #endregion
    }
}
