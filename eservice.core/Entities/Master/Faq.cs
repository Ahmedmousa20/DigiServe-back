using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Master;

[Table("Faq", Schema = "Master")]
public class Faq : TransactionEntityBase
{
    [StringLength(500)]
    [Required]
    public string FaqQuestion { get; set; }

    [StringLength(500)]
    public string FaqQuestionAr { get; set; }

    [StringLength(4000)]
    public string FaqAnswer { get; set; }

    [StringLength(4000)]
    public string FaqAnswerAr { get; set; }

    public bool IsActive { get; set; }
}
