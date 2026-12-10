namespace core.Models.Accounts.CharitableOrganizations.WriteModels;

public sealed class WriteCharitableOrganizationsDataModel : IModelMarker
{
    public WriteCharitableOrganizationsRegistrationDataModel RegistrationDataModel { get; set; }
    public WriteCharitableOrganizationsLocationDataModel LocationDataModel { get; set; }
    public WriteCharitableOrganizationsAccountDataModel AccountDataModel { get; set; }
    public WriteCharitableOrganizationsVerifyDataModel VerifyDataModel { get; set; }
    public WriteCharitableOrganizationsAcceptanceModel AcceptanceDataModel { get; set; }
}
