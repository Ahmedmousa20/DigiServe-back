namespace core.Models.Accounts.TrainingCenters.WriteModels;

public sealed class WriteTrainingCenterDataModel : IModelMarker
{
    public WriteTrainingCenterRegistrationDataModel RegistrationDataModel { get; set; }
    public WriteTrainingCenterLocationDataModel LocationDataModel { get; set; }
    public WriteTrainingCenterAccountDataModel AccountDataModel { get; set; }
    public WriteTrainingCenterVerifyDataModel VerifyDataModel { get; set; }
    public WriteTrainingCenterAcceptanceModel AcceptanceDataModel { get; set; }
}
