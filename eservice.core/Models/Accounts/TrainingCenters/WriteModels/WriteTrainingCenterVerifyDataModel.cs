using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.TrainingCenters.WriteModels;

public class WriteTrainingCenterVerifyDataModel
{
    /// <summary>
    /// البريد الالكتروني للمنشأة
    /// </summary>
    [StringLength(250)]
    public string? Email { get; set; }
}
