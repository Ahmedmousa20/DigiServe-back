using core.Models.services.Exhibition;
using core.Models.services.Exhibition.Informatives;

namespace core.Models.Services.Exhibition.Awarenesses.New.Steps;

public class AwarenessAttendanceModel
{
    public int? LocalAttendeesNumber { get; set; }

    public int? InternationalAttendeesNumber { get; set; }

    public string? GroupName { get; set; }

    public string? PaymentValue { get; set; }

    public ICollection<ExhibitionPaymentMethodsModel>? AwarenessPaymentMethods { get; set; } =
        new List<ExhibitionPaymentMethodsModel>();

    public ICollection<ExhibitionTargetGroupsModel> AwarenessTargetGroups { get; set; } =
        new List<ExhibitionTargetGroupsModel>();

    public string? OtherPaymentMethod { get; set; }
}
