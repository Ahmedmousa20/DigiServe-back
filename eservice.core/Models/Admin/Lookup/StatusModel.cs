using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class StatusModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    [StringLength(250)]
    public string? Name { get; set; }

    [StringLength(250)]
    public string? NameAr { get; set; }
    public bool IsActive { get; set; }
}
