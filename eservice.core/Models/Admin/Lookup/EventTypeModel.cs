using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class EventTypeModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(250)]
    [Required]
    public string EventTypeE { get; set; }

    [StringLength(250)]
    public string EventTypeAr { get; set; }

    public bool IsActive { get; set; }
}
