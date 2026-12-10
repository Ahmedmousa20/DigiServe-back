using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace core.Entities.Services.Summit;

public class SummitSideEvent : TransactionEntityBase
{
    public string Name { get; set; }
    public string? DocId { get; set; }
    public string? DocName { get; set; }

    [StringLength(4000)]
    public string Description { get; set; }
}
