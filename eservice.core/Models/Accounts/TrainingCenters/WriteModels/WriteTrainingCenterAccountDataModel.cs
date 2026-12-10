namespace core.Models.Accounts.TrainingCenters.WriteModels;

public sealed class WriteTrainingCenterAccountDataModel
{
    /// <summary>
    /// هاتف مدير الحساب
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    public string? WebsiteUrl { get; set; }
}
