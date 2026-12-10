namespace integration.Helpers;

public static class FlowableConstants
{
    public static class Variables
    {
        public const string IsGovernment = "isGovernment";
        public const string LinkedAccountId = "linkedAccountId";
        public const string ApplicantUserProfileId = "applicantUserProfileId";
        public const string ApplicationInboxId = "applicationInboxId";
        public const string RequestNumber = "requestNumber";
        public const string ApplicantUserId = "applicantUserId";
        public const string ForcedReviewLevel = "forcedReviewLevel";
        public const string CurrentAssigneeUserId = "currentAssigneeUserId";
        public const string CurrentAssigneeRole = "currentAssigneeRole";
        public const string LastAssigneeUserId = "lastAssigneeUserId";
        public const string LastAssigneeRole = "lastAssigneeRole";
        public const string ReturnAssignee = "returnAssignee";
        public const string Decision = "decision";
        public const string ServiceType = "serviceType";
        public const string ExternalMessage = "externalMessage";
        public const string InternalMessage = "internalMessage";
        public const string RequireLog = "requireLog";
        public const string ReturnedForModification = "returnedForModification";
        public const string ReturnedAfterModification = "returnedAfterModification";
        public const string RequiredPaymentOnCreate = "requiredPaymentOnCreate";
        public const string IsDateChanged = "isDateChanged";
        public const string IsPlaceChanged = "isPlaceChanged";
        public const string IsEventHeldOnSeparateDays = "isEventHeldOnSeparateDays";
        public const string IsNeedCivilDefenseBeforeLicenseIssued = "isNeedCivilDefenseBeforeLicenseIssued";
    }

    // userTask ids shared by the new, modification, cancellation and visa workflows
    public static class TaskDefinitionKeys
    {
        public const string LicenseManagerReview = "licenseManagerReviewTask";
        public const string GeneralManagerReview = "generalManagerReviewTask";
    }
}
