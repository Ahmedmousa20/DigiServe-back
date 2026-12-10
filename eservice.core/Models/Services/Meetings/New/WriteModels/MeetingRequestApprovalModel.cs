namespace core.Models.services.Meetings.New.WriteModels;

public record MeetingRequestApprovalModel
{
    public bool? ConditionsAndTermsApproval { get; init; }
    public bool? FinancialFeesApproval { get; init; }
    public bool? InformationCorrectApproval { get; init; }
    public bool? ElectronicPortalApproval { get; init; }
    public string? ApplicantNotesOnRequest { get; set; }
    public MeetingRequestApprovalModel(
        bool conditionsAndTermsApproval,
        bool financialFeesApproval,
        bool informationCorrectApproval,
        bool electronicPortalApproval
    )
    {
        ConditionsAndTermsApproval = conditionsAndTermsApproval;
        FinancialFeesApproval = financialFeesApproval;
        InformationCorrectApproval = informationCorrectApproval;
        ElectronicPortalApproval = electronicPortalApproval;
    }

    public MeetingRequestApprovalModel() { }

    public bool IsValid() =>
        ConditionsAndTermsApproval.HasValue
        && ConditionsAndTermsApproval.Value
        && FinancialFeesApproval.HasValue
        && FinancialFeesApproval.Value
        && InformationCorrectApproval.HasValue
        && InformationCorrectApproval.Value;
}
