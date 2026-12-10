using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Accounts.CharitableOrganizations;
using core.Entities.Accounts.Comapanies;
using core.Entities.Accounts.Governmentals;
using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using core.Entities.Accounts.Speakers;
using core.Entities.Accounts.TrainingCenters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Auth;
using core.Entities.Setting;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Accounts;

[Index(nameof(RequestNumber), IsUnique = true)]
[Table(nameof(LinkedAccount), Schema = nameof(Accounts))]
public sealed class LinkedAccount : TransactionEntityBase
{
    public string RequestId { get; set; }

    public string RequestNumber { get; set; }

    /// <summary>
    ///  نوع الجهة
    /// </summary>
    public int EntityTypeId { get; set; }

    /// <summary>
    /// حساب المستخدم مقدم الطلب
    /// </summary>
    public int? UserProfileId { get; set; }

    /// <summary>
    /// حالة الحساب
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    ///  رقم الحساب
    /// </summary>
    [StringLength(600)]
    public int Number { get; set; }

    /// <summary>
    /// هاتف مدير الحساب
    /// </summary>
    [StringLength(600)]
    public string PhoneNumber { get; set; }

    /// <summary>
    /// هل تم التحقق من رقم الهاتف
    /// </summary>
    public bool IsPhoneNumberVerified { get; set; }

    /// <summary>
    /// اسم مدير الحساب بالانجليزية
    /// </summary>
    [StringLength(600)]
    public string Name { get; set; }

    /// <summary>
    /// اسم مدير الحساب بالعربي
    /// </summary>
    [StringLength(600)]
    public string NameAr { get; set; }

    /// <summary>
    /// بريد مدير الحساب
    /// </summary>
    [StringLength(600)]
    public string Email { get; set; }

    public bool IsServiceSuspended { get; set; }

    /// <summary>
    /// account template ar doc id
    /// </summary>
    public string? ArDocId { get; set; }

    /// <summary>
    /// account template en doc id
    /// </summary>
    public string? EnDocId { get; set; }

    public Company? Company { get; set; }
    public Governmental? Governmental { get; set; }
    public CapabilitiesHeadquarter? CapabilitiesHeadquarter { get; set; }
    public Speaker? Speaker { get; set; }
    public ProfessionalScientificHealthAssociation ProfessionalScientificHealthAssociation { get; set; }
    public TrainingCenter TrainingCenter { get; set; }

    public CharitableOrganization CharitableOrganization { get; set; }
    public UserProfile UserProfile { get; set; }

    public EntityType EntityType { get; set; }
    public Status Status { get; set; }
}
