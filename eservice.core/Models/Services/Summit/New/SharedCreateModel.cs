using Core.Entities;

namespace core.Models.Services.Summit.New;

public class SharedCreateModel : TransactionEntityBaseWithoutReleations
{
    public string? RequestNumber { get; set; }
    public ServiceAttachmentModel ServiceAttachmentModel { get; set; }
    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
}
