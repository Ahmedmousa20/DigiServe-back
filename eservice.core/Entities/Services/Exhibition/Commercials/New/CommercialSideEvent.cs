using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialSideEvent), Schema = nameof(Exhibition))]
public class CommercialSideEvent : TransactionEntityBase
{
    public string Name { get; set; }
    public string? DocId { get; set; }
    public string? DocName { get; set; }

    [StringLength(4000)]
    public string Description { get; set; }

    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
