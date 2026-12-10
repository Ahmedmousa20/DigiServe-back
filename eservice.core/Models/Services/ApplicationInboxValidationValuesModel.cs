namespace core.Models.Services;

public class ApplicationInboxValidationValuesModel
{
    public bool IsNotAppliedBefore { get; set; }
    public bool IsPendingCancellationOrModificationsRequests { get; set; }
    public bool IsLicensingIssuedWithValidEnddate { get; set; }

    public string PendingCancellationOrModificationsRequestNumbers { get; set; }
    public string LicenseIssuedRequestNumbers { get; set; }
}
