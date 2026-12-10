using core.Extensions;
using static core.Enum.Enum;

namespace integration.Models;

public class StartProcessRequestModel
{
    public StartProcessRequestModel(
        int applicationInboxId,
        int linkedAccountId,
        int applicantUserProfileId,
        string requestNumber,
        string applicantUserId,
        bool isGovernment,
        string serviceType,
        RequestProcessType requestProcessType,
        bool requireLog = true,
        bool requiredPaymentOnCreate = false,
        bool isEventHeldOnSeparateDays = false,
        bool isDateChanged = false,
        bool isPlaceChanged = false,
        bool isNeedCivilDefenseBeforeLicenseIssued = false
    )
    {
        ApplicationInboxId = applicationInboxId;
        ApplicantUserProfileId = applicantUserProfileId;
        LinkedAccountId = linkedAccountId;
        RequestNumber = requestNumber;
        ApplicantUserId = applicantUserId;
        IsGovernment = isGovernment;
        ServiceType = serviceType;
        RequestProcessType = requestProcessType;
        RequireLog = requireLog;
        RequiredPaymentOnCreate = requiredPaymentOnCreate;
        IsEventHeldOnSeparateDays = isEventHeldOnSeparateDays;
        IsDateChanged = isDateChanged;
        IsPlaceChanged = isPlaceChanged;
        IsNeedCivilDefenseBeforeLicenseIssued = isNeedCivilDefenseBeforeLicenseIssued;
    }

    public StartProcessRequestModel() { }

    public RequestProcessType RequestProcessType { get; set; }
    public int ApplicationInboxId { get; set; } = default!;
    public int LinkedAccountId { get; set; }
    public int ApplicantUserProfileId { get; set; }
    public string ApplicantUserId { get; set; }
    public string RequestNumber { get; set; }
    public bool IsGovernment { get; set; }
    public string ServiceType { get; set; }
    public bool RequireLog { get; set; }
    public bool RequiredPaymentOnCreate { get; set; }
    public bool IsEventHeldOnSeparateDays { get; set; }
    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }
    public bool IsNeedCivilDefenseBeforeLicenseIssued { get; set; }

    public static StartProcessRequestModel CreateVisaProcess(
        string requestNumber,
        string applicantUserId,
        int applicantUserProfileId,
        int applicationInboxId,
        int linkedAccountId
    )
    {
        return new StartProcessRequestModel()
        {
            IsGovernment = true,
            ServiceType = nameof(core.Enum.Enum.ServiceType.VisaAttestationRequest),
            RequiredPaymentOnCreate = false,
            IsEventHeldOnSeparateDays = false,
            IsNeedCivilDefenseBeforeLicenseIssued = false,
            RequestNumber = requestNumber,
            ApplicantUserId = applicantUserId,
            ApplicantUserProfileId = applicantUserProfileId,
            ApplicationInboxId = applicationInboxId,
            RequestProcessType = core.Enum.Enum.RequestProcessType.VisaAttestationRequest,
            LinkedAccountId = linkedAccountId,
        };
    }

    public List<FlowableVariableModel> GetVariablesToStartProcess(string? serviceType) =>
        new()
        {
            new()
            {
                Name = "isGovernment",
                Value = IsGovernment,
                Type = "boolean",
            },
            new()
            {
                Name = "linkedAccountId",
                Value = LinkedAccountId,
                Type = "integer",
            },
            new()
            {
                Name = "applicantUserProfileId",
                Value = ApplicantUserProfileId,
                Type = "integer",
            },
            new()
            {
                Name = "applicationInboxId",
                Value = ApplicationInboxId,
                Type = "integer",
            },
            new()
            {
                Name = "requestNumber",
                Value = RequestNumber,
                Type = "string",
            },
            new()
            {
                Name = "applicantUserId",
                Value = ApplicantUserId,
                Type = "string",
            },
            new()
            {
                Name = "forcedReviewLevel",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "currentAssigneeUserId",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "currentAssigneeRole",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "lastAssigneeUserId",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "lastAssigneeRole",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "decision",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "serviceType",
                Value = serviceType.HasValue() ? serviceType : string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "externalMessage",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "internalMessage",
                Value = string.Empty,
                Type = "string",
            },
            new()
            {
                Name = "requireLog",
                Value = RequireLog,
                Type = "boolean",
            },
            new()
            {
                Name = "returnedForModification",
                Value = false,
                Type = "boolean",
            },
            new()
            {
                Name = "returnedAfterModification",
                Value = false,
                Type = "boolean",
            },
            new()
            {
                Name = "requiredPaymentOnCreate",
                Value = RequiredPaymentOnCreate,
                Type = "boolean",
            },
            new()
            {
                Name = "isDateChanged",
                Value = IsDateChanged,
                Type = "boolean",
            },
            new()
            {
                Name = "isPlaceChanged",
                Value = IsPlaceChanged,
                Type = "boolean",
            },
            new()
            {
                Name = "isEventHeldOnSeparateDays",
                Value = IsEventHeldOnSeparateDays,
                Type = "boolean",
            },
            new()
            {
                Name = "isNeedCivilDefenseBeforeLicenseIssued",
                Value = IsNeedCivilDefenseBeforeLicenseIssued,
                Type = "boolean",
            },
        };
}
