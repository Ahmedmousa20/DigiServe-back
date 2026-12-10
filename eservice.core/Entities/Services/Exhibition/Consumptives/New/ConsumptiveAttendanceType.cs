using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveAttendanceType), Schema = nameof(Exhibition))]
public class ConsumptiveAttendanceType : TransactionEntityBase
{
    /// <summary>
    ///  طريقة الدفع
    /// </summary>
    public int? FkAttendanceType { get; set; }
    public int FkConsumptiveId { get; set; }

    [ForeignKey(nameof(FkAttendanceType))]
    public LookUp AttendanceType { get; set; }

    [ForeignKey(nameof(FkConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
