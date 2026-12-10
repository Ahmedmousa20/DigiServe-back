using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

public class ConsumptiveDateModel : ExhibitionDateModel
{
    /// <summary>
    /// هل تعقد الفعاله فى ايام منفصله؟
    /// </summary>
    public bool? IsEventHeldOnSeparateDays { get; set; }

    /// <summary>
    /// اجمالى عدد الايام
    /// </summary>
    public int? TotalDays { get; set; }
    public string? TotalPaymentValue { get; set; }
    public TimeOnly? TimeFrom { get; set; }

    public TimeOnly? TimeTo { get; set; }
    public ICollection<ConsumptiveDatesModel>? ConsumptiveDates { get; set; } = new List<ConsumptiveDatesModel>();
}
