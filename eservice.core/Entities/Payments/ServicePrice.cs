using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Master;

namespace core.Entities.Payments;

[Table(nameof(ServicePrice), Schema = "Payment")]
public sealed class ServicePrice : InternalTransactionEntityBase, IEntityMarker
{
    public double New { get; set; }
    public double ModificatonDate { get; set; }
    public double ModificatonLocation { get; set; }
    public double Cancellation { get; set; }
    public bool? Local { get; set; }
    public int WeekDurationInDays { get; set; }
    public int NumberOfWeeks { get; set; }
    public int FkServiceId { get; set; }

    [ForeignKey(nameof(FkServiceId))]
    public Service Service { get; set; }
}
