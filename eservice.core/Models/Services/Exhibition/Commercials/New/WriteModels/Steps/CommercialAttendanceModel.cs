using core.Models.services.Exhibition.Informatives;

namespace core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

public class CommercialAttendanceModel
{
    public int? LocalAttendeesNumber { get; set; }

    public int? InternationalAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور الرجالي المحلي
    /// </summary>
    public int? LocalMenAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور النسائي المحلي
    /// </summary>
    public int? LocalWomenAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور الرجالي الدولي
    /// </summary>
    public int? InternationalMenAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور النسائي الدولي
    /// </summary>
    public int? InternationalWomenAttendeesNumber { get; set; }

    /// <summary>
    /// هل الفعاليه محلي؟
    /// </summary>
    public bool IsLocalEvent { get; set; }

    public string? GroupName { get; set; }
    public bool? HasFees { get; set; }
    public string? PaymentValue { get; set; }

    public ICollection<ExhibitionTargetGroupsModel> CommercialTargetGroups { get; set; } =
        new List<ExhibitionTargetGroupsModel>();
}
