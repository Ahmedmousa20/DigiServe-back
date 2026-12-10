using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.VisaAttestationsRequests;

[Table(nameof(VisaAttestationRequest), Schema = nameof(Services))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class VisaAttestationRequest : TransactionEntityBase, IModelMarker
{
    public string RequestNumber { get; set; }

    public string ParentRequestNumber { get; set; }

    /// <summary>
    /// رقم الطلب الصادر من وزارة الخارجية الخاص بالتأشيرات.
    /// </summary>
    public string MinistryOfForeignAffairsRequestNumber { get; set; }

    /// <summary>
    /// عدد التأشيرات المطلوب تصديقها.
    /// </summary>
    public int VisasCount { get; set; }

    /// <summary>
    /// ملاحظات إضافية على طلب تصديق التأشيرة.
    /// </summary>
    public string Notes { get; set; }

    /// <summary>
    /// تعهد مقدم الطلب بأن المعلومات الموجودة في هذا النموذج صحيحة.
    /// </summary>
    public bool ConfirmInformationAccuracy { get; set; }

    /// <summary>
    /// تعهد مقدم الطلب بالالتزام بالضوابط والشروط.
    /// </summary>
    public bool AgreeToTermsAndConditions { get; set; }
}
