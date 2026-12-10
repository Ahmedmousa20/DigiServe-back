using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Master;

[Table("AboutUs", Schema = "Master")]
public class AboutUs : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Address { get; set; }

    [StringLength(250)]
    [Required]
    public string AddressAr { get; set; }

    [StringLength(4000)]
    [Required]
    public string Descreption { get; set; }

    [StringLength(4000)]
    [Required]
    public string DescreptionAr { get; set; }
    public bool IsActive { get; set; } = true;
}
