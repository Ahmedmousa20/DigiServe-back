namespace core.Models.Services.VisaAttestation.WriteModels;

public class VisaAttestationRequestApprovalModel
{
    /// <summary>
    /// تعهد مقدم الطلب بأن المعلومات الموجودة في هذا النموذج صحيحة.
    /// </summary>
    public bool ConfirmInformationAccuracy { get; set; }

    /// <summary>
    /// تعهد مقدم الطلب بالالتزام بالضوابط والشروط.
    /// </summary>
    public bool AgreeToTermsAndConditions { get; set; }
}
