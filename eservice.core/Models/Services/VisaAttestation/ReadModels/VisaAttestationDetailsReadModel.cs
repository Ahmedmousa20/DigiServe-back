using Core.Entities;
using Core.Models.Login;
using core.Models.services;
using core.Models.Services.RequestActionLogs;

namespace core.Models.Services.VisaAttestation.ReadModels;

public class VisaAttestationDetailsReadModel : TransactionEntityBase, IModelMarker
{
    public string? RequestNumber { get; set; }

    public string? ParentRequestNumber { get; set; }

    /// <summary>
    /// رقم الطلب الصادر من وزارة الخارجية الخاص بالتأشيرات.
    /// </summary>
    public string? MinistryOfForeignAffairsRequestNumber { get; set; }

    /// <summary>
    /// عدد التأشيرات المطلوب تصديقها.
    /// </summary>
    public int? VisasCount { get; set; }

    /// <summary>
    /// ملاحظات إضافية على طلب تصديق التأشيرة.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// تعهد مقدم الطلب بأن المعلومات الموجودة في هذا النموذج صحيحة.
    /// </summary>
    public bool ConfirmInformationAccuracy { get; set; }

    /// <summary>
    /// تعهد مقدم الطلب بالالتزام بالضوابط والشروط.
    /// </summary>
    public bool AgreeToTermsAndConditions { get; set; }

    public int? FKServiceId { get; set; }

    public string? StatusEn { get; set; }

    public string? StatusAr { get; set; }

    public ApplicantInboxRequestModel? ApplicationInboxRequest { get; set; }
    public List<RequestActionLogModel> RequestActionLogs { get; set; } = new List<RequestActionLogModel>();
    public UserProfileModel CreationUser { get; set; }
}
