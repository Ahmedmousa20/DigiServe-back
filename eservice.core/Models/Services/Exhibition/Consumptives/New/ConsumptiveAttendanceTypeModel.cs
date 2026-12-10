using core.Models.Admin.Lookup;

namespace core.Entities.Services.Exhibition.Consumptives.New;

public class ConsumptiveAttendanceTypeModel
{
    /// <summary>
    ///  طريقة الدفع
    /// </summary>
    public int? FkAttendanceType { get; set; }
    public int? FkConsumptiveId { get; set; }
    public LookupModel AttendanceType { get; set; }
}
