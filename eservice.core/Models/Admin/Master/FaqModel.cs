using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Master;

public class FaqModel : TransactionEntityBaseWithoutReleations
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
