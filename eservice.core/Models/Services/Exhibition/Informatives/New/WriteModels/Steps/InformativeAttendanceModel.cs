namespace core.Models.services.Exhibition.Informatives.Steps;

public class InformativeAttendanceModel
{
    public int? LocalAttendeesNumber { get; set; }

    public int? InternationalAttendeesNumber { get; set; }

    public string? GroupName { get; set; }

    public string? PaymentValue { get; set; }
    public bool HasFees { get; set; }

    public ICollection<ExhibitionPaymentMethodsModel>? InformativePaymentMethods { get; set; } =
        new List<ExhibitionPaymentMethodsModel>();

    public ICollection<ExhibitionTargetGroupsModel> InformativeTargetGroups { get; set; } =
        new List<ExhibitionTargetGroupsModel>();

    public string? OtherPaymentMethod { get; set; }
}
