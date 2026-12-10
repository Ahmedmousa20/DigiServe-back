using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class MessageTypeModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(20)]
    [Required]
    public string MessageCode { get; set; }

    [StringLength(250)]
    [Required]
    public string MessageTypeE { get; set; }

    [StringLength(250)]
    public string MessageTypeAr { get; set; }

    public bool IsActive { get; set; }
}
