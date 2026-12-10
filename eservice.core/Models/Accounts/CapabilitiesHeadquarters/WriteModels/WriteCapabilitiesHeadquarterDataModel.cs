namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public sealed class WriteCapabilitiesHeadquarterDataModel : IModelMarker
{
    public WriteCapabilitiesHeadquarterRegistrationDataModel RegistrationDataModel { get; set; }
    public WriteCapabilitiesHeadquarterLocationDataModel LocationDataModel { get; set; }
    public WriteCapabilitiesHeadquarterAccountDataModel AccountDataModel { get; set; }
    public WriteCapabilitiesHeadquarterVerifyDataModel VerifyDataModel { get; set; }
    public WriteHallDataModel HallsDataModel { get; set; }
    public WriteCapabilitiesHeadquarterAcceptanceModel AcceptanceDataModel { get; set; }
}
