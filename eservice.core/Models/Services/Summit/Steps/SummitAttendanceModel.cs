using core.Models.services.Summit;

namespace core.Models.Services.Summit.Steps;

public class SummitAttendanceModel
{
    public int? LocalAttendeesNumber { get; set; }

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
    public int? InternationalAttendeesNumber { get; set; }

    /// <summary>
    /// هل الفعاليه محلي؟
    /// </summary>
    public bool? IsLocalEvent { get; set; }

    public string? GroupName { get; set; }
    public bool? HasFees { get; set; }
    public string? PaymentValue { get; set; }

    public ICollection<SummitTargetGroupsModel>? SummitTargetGroups { get; set; } = new List<SummitTargetGroupsModel>();
}
