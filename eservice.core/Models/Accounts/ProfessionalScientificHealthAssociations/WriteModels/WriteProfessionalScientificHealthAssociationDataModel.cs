namespace core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;

public sealed class WriteProfessionalScientificHealthAssociationDataModel : IModelMarker
{
    public WriteProfessionalScientificHealthAssociationRegistrationDataModel RegistrationDataModel { get; set; }
    public WriteProfessionalScientificHealthAssociationLocationDataModel LocationDataModel { get; set; }
    public WriteProfessionalScientificHealthAssociationAccountDataModel AccountDataModel { get; set; }
    public WriteProfessionalScientificHealthAssociationVerifyDataModel VerifyDataModel { get; set; }
    public WriteProfessionalScientificHealthAssociationAcceptanceModel AcceptanceDataModel { get; set; }
}
