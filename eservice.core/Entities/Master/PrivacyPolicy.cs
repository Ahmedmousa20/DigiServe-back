using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Master;

[Table("PrivacyPolicy", Schema = "Master")]
public class PrivacyPolicy : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Address { get; set; }
    public string AddressAr { get; set; }
    public string Descreption { get; set; }
    public string DescreptionAr { get; set; }
    public bool IsActive { get; set; }
}
