using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.services.Exhibition;
using core.Models.services.Exhibition.Informatives;

namespace core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

public class ConsumptiveAttendanceModel
{
    /// <summary>
    /// عدد الحضور
    /// </summary>
    public int? AttendeesNumber { get; set; }

    public string? GroupName { get; set; }
    public bool? HasFees { get; set; }
    public string? PaymentValue { get; set; }
    public string? OtherPaymentMethod { get; set; }

    public ICollection<ExhibitionTargetGroupsModel> ConsumptiveTargetGroups { get; set; } =
        new List<ExhibitionTargetGroupsModel>();

    public ICollection<ExhibitionPaymentMethodsModel>? ConsumptivePaymentMethods { get; set; } =
        new List<ExhibitionPaymentMethodsModel>();

    public ICollection<ConsumptiveAttendanceTypeModel>? ConsumptiveAttendanceType { get; set; } =
        new List<ConsumptiveAttendanceTypeModel>();
}
