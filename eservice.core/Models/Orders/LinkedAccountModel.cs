using System.ComponentModel.DataAnnotations;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using core.Models.Accounts.Governmentals;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using core.Models.Accounts.Profiles;
using core.Models.Accounts.TrainingCenters.ReadModels;
using core.Models.Payments;
using core.Models.Setting;
using Core.Entities;
using Core.Entities.Admin.Lookup;

namespace core.Models.Orders;

public sealed class LinkedAccountModel : TransactionEntityBaseWithoutReleations, IModelMarker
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
    public int UserProfileId { get; set; }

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

    /// <summary>
    /// account template ar doc id
    /// </summary>
    public string? ArDocId { get; set; }

    /// <summary>
    /// account template en doc id
    /// </summary>
    public string? EnDocId { get; set; }
    public string? CancelLinkedAccountNote { get; set; }
    public EntityTypeModel EntityType { get; set; }

    public CompanyModel Company { get; set; }
    public ReadGovernmentalModel Governmental { get; set; }
    public ReadProfessionalScientificHealthAssociationModel ProfessionalScientificHealthAssociation { get; set; }
    public ReadTrainingCenterModel TrainingCenter { get; set; }
    public ReadCharitableOrganizationsModel CharitableOrganization { get; set; }
    public InvoiceModel? Invoice { get; set; }

    /// <summary>
    /// رسوم التسجيل
    /// </summary>
    public decimal RegistrationFee { get; set; }
    public Status Status { get; set; }
    public List<AvailableServiceData> AvailableServices { get; set; } = new();
}
