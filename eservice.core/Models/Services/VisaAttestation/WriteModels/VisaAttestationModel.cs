namespace core.Models.Services.VisaAttestation.WriteModels;

public class VisaAttestationModel : IModelMarker
{
    public int? Id { get; set; }
    public string? RequestNumber { get; set; }

    public string? ParentRequestNumber { get; set; }

    /// <summary>
    /// رقم الطلب الصادر من وزارة الخارجية الخاص بالتأشيرات.
    /// </summary>
    public string? MinistryOfForeignAffairsRequestNumber { get; set; }

    /// <summary>
    /// عدد التأشيرات المطلوب تصديقها.
    /// </summary>
    public int VisasCount { get; set; }

    /// <summary>
    /// ملاحظات إضافية على طلب تصديق التأشيرة.
    /// </summary>
    public string? Notes { get; set; }

    public int? FKServiceId { get; set; }
}
