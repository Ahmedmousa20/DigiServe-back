using eservice.integration.SaudiMinistryCommerce.Service;

namespace Services.Error;

public static class ErrorMessages
{
    #region Generic Error Keys
    public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";
    public const string NotFound = "RESOURCE_NOT_FOUND";
    public const string Conflict = "RESOURCE_CONFLICT";
    public const string RecordModifiedByAnotherUser = "RECORD_MODIFIED_BY_ANOTHER_USER";
    public const string DuplicateRecord = "DUPLICATE_RECORD";
    public const string BadRequest = "BAD_REQUEST";
    public const string CANNOT_VIOLATE_250_LENGTH = "CANNOT_VIOLATE_250_LENGTH";
    public const string CANNOT_EXCEED_CHARACTERS = "CANNOT_EXCEED_{MaxLength}_CHARACTERS";

    // New error constants for improved validation
    public const string InvalidId = "INVALID_ID";
    public const string RequiredVersion = "REQUIRED_VERSION";
    public const string InvalidInput = "INVALID_INPUT";
    public const string RequiredInput = "{PropertyName}_REQUIRED_INPUT";
    public const string InvalidPagingParams = "INVALID_PAGING_PARAMS";
    public const string InvalidPageNumber = "INVALID_PAGE_NUMBER";
    public const string InvalidPageSize = "INVALID_PAGE_SIZE";
    public const string InvalidSortField = "INVALID_SORT_FIELD";
    public const string SerializationError = "SERIALIZATION_ERROR";
    #endregion

    #region Authentication Error Keys
    public const string UserNameOrPasswordInvalid = "AUTH_INVALID_CREDENTIALS";
    public const string UserNotActive = "AUTH_USER_NOT_ACTIVE";
    public const string WrongOtp = "AUTH_INVALID_OTP";
    public const string OtpExpired = "AUTH_OTP_EXPIRED";
    public const string UserNameAlreadyExists = "AUTH_USER_NAME_EXISTS";
    public const string InvalidUserName = "AUTH_INVALID_USER_NAME";
    public const string NationalIdAlreadyExists = "AUTH_NATIONAL_ID_EXISTS";
    public const string EmailAlreadyExists = "AUTH_Email_EXISTS";
    public const string InvalidRoles = "AUTH_INVALID_ROLES";
    public const string UserNotFound = "AUTH_USER_NOT_FOUND";
    public const string UserCreationFailed = "AUTH_USER_CREATION_FAILED";
    public const string NoRefreshTokenFound = "AUTH_NO_REFRESH_TOKEN_FOUND";
    public const string InvalidRefreshToken = "AUTH_INVALID_REFRESH_TOKEN";
    public const string RefreshTokenExpired = "AUTH_REFRESH_TOKEN_EXPIRED";
    public const string ForbiddenAccess = "AUTH_FORBIDDEN_ACCESS";
    public const string ForbiddenAction = "AUTH_FORBIDDEN_ACTION";
    public const string PasswordMinLength = "PASSWORD_MIN_LENGTH";
    public const string PasswordRequiresDigit = "AUTH_PASSWORD_REQUIRES_DIGIT";
    public const string PasswordRequiresLower = "AUTH_PASSWORD_REQUIRES_LOWER";
    public const string PasswordRequiresUpper = "AUTH_PASSWORD_REQUIRES_UPPER";
    public const string PasswordRequiresSpecialCharacter = "AUTH_PASSWORD_REQUIRES_SPECIAL";
    public const string InvalidNationalId = "AUTH_INVALID_NATIONAL_ID";
    public const string RegistrationRoleNotConfigured = "AUTH_REGISTRATION_ROLE_NOT_CONFIGURED";
    public const string B100_AFATH_THERE_IS_ACTIVE_TRX = "B100_AFATH_THERE_IS_ACTIVE_TRX";
    public const string NATIONAL_ID_NOT_REGISTERD = "NATIONAL_ID_NOT_REGISTERD";

    #endregion

    #region Password Reset Error Keys
    public const string PasswordResetRateLimited = "PASSWORD_RESET_RATE_LIMITED";
    public const string PasswordResetInvalidToken = "PASSWORD_RESET_INVALID_TOKEN";
    public const string PasswordResetTokenExpired = "PASSWORD_RESET_TOKEN_EXPIRED";
    public const string PasswordResetFailed = "PASSWORD_RESET_FAILED";
    public const string PasswordResetUserNotFound = "PASSWORD_RESET_USER_NOT_FOUND";
    public const string PasswordResetUserNotActive = "PASSWORD_RESET_USER_NOT_ACT";
    public const string PasswordResetLinkSent = "RESET_LINK_SENT";

    #endregion

    #region Business Logic Error Keys
    public const string ValidationFailed = "VALIDATION_FAILED";
    #endregion

    #region System Error Keys
    public const string BadRequest_MissingParameter = "BADREQUEST_MISSING_PARAMETER";
    public const string BadRequest_InvalidArgument = "BADREQUEST_INVALID_ARGUMENT";
    public const string Auth_AccessDenied = "AUTH_ACCESS_DENIED";
    public const string Server_NotImplemented = "SERVER_NOT_IMPLEMENTED";
    public const string Server_Timeout = "SERVER_TIMEOUT";
    public const string Server_InvalidOperation = "SERVER_INVALID_OPERATION";
    public const string Server_InternalError = "SERVER_INTERNAL_ERROR";
    public const string Auth_ExternalError = "AUTH_EXTERNAL_ERROR";
    public const string Stored_ExternalError = "STORED_EXTERNAL_ERROR";
    #endregion

    #region shared messages
    public const string PASSSWORD_VIOLATE_REGULAR_VALIDATION = "PASSSWORD_VIOLATE_REGULAR_VALIDATION";
    public const string PASSSWORD_IS_REQUIRED = "PASSSWORD_IS_REQUIRED";
    public const string PASSSWORD_NOT_CORRECT = "PASSSWORD_NOT_CORRECT";
    public const string EMAIL_NOT_VALID = "EMAIL_NOT_VALID";
    public const string PHONE_NOT_VALID = "PHONE_NOT_VALID";
    public const string EMAIL_IS_REQUIRED = "EMAIL_IS_REQUIRED";
    public const string EMAIL_NOT_EXIST = "EMAIL_NOT_EXIST";
    public const string PHONE_NOT_EXIST = "PHONE_NOT_EXIST";
    public const string PHONE_ALREADY_EXIST = "PHONE_ALREADY_EXIST";
    public const string PHONE_IS_REQUIRED = "PHONE_IS_REQUIRED";
    public const string OTP_NOT_VALID = "OTP_NOT_VALID";
    public const string Number_NOT_VALID = "Number_NOT_VALID";
    public const string Name_NOT_VALID = "Name_NOT_VALID";
    public const string OTP_NOT_VERIFIED = "OTP_NOT_VERIFIED";
    public const string COMFIRMED_PASSWORD_MUST_MATCH_PASSORD = "COMFIRMED_PASSWORD_MUST_MATCH_PASSORD";
    public const string MUST_WAIT_FIRST_INTERVAL_TO_SEND_ANOTHER_OTP = "MUST_WAIT_FIRST_INTERVAL_TO_SEND_ANOTHER_OTP";
    public const string COMMERCIAL_REGISTRY_NATIONAL_NUMBER_IS_REQUIRED =
        "COMMERCIAL_REGISTRY_NATIONAL_NUMBER_IS_REQUIRED";
    public const string COMMERCIAL_REGISTRY_NATIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600 =
        "COMMERCIAL_REGISTRY_NATIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600";
    public const string LINKED_ACCOUNT_NOT_REGISTERD = "LINKED_ACCOUNT_NOT_REGISTERD";
    public const string LINKED_ACCOUNT_NOT_FOUND = "LINKED_ACCOUNT_NOT_FOUND";
    public const string STATUS_NOT_FOUND = "STATUS_NOT_FOUND";
    public const string MUST_CHOSE_LINKED_ACCOUNT = "MUST_CHOSE_LINKED_ACCOUNT";
    public const string LINKED_ACCOUNT_NOT_EXIST = "LINKED_ACCOUNT_NOT_EXIST";
    public const string NO_CHANGES_DETECTED = "NO_CHANGES_DETECTED";
    public const string ATTACHMENT_IS_REQUIRED = "ATTACHMENT_IS_REQUIRED";
    public const string NATIONALITY_NOT_EXIST = "NATIONALITY_NOT_EXIST";
    public const string ACCOUNT_DATA_TARGET_NOT_EXTERNAL_USER = "ACCOUNT_DATA_TARGET_NOT_EXTERNAL_USER";
    public const string INAVLID_WEBSITE_URL = "INAVLID_WEBSITE_URL";
    public const string Name_NOT_EXIST = "Name_NOT_EXIST";
    public const string UNION_NUMBER_REQUIRED = "UNION_NUMBER_REQUIRED";
    public const string UNION_NUMBER_VIOLATE_MAX_LENGTH = "UNION_NUMBER_VIOLATE_MAX_LENGTH";
    public const string LINKED_ACCOUNT_FINIFHED = "LINKED_ACCOUNT_FINIFHED";
    public const string BUILDING_NUMBER_IS_REQUIRED = "BUILDING_NUMBER_IS_REQUIRED";
    public const string BUILDING_NUMBER_VOILATE_LEGAL_LENGTH_600 = "BUILDING_NUMBER_VOILATE_LEGAL_LENGTH_600";
    public const string WEBSITE_URL_VOILATE_LEGAL_LENGTH_600 = "WEBSITE_URL_VOILATE_LEGAL_LENGTH_600";
    public const string REGION_NAME_VOILATE_LEGAL_LENGTH_600 = "REGION_NAME_VOILATE_LEGAL_LENGTH_600";
    public const string REGION_NAME_IS_REQUIRED = "REGION_NAME_IS_REQUIRED";
    public const string LICENCE_COUNTRY_NUMBER_IS_REQUIRED = "LICENCE_COUNTRY_NUMBER_IS_REQUIRED";
    public const string LICENCE_COUNTRY_NUMBER_VOILATE_LEGAL_LENGTH_600 =
        "LICENCE_COUNTRY_NUMBER_VOILATE_LEGAL_LENGTH_600";
    public const string POST_NUMBER_IS_REQUIRED = "POST_NUMBER_IS_REQUIRED";
    public const string POST_NUMBER_VOILATE_LEGAL_LENGTH_600 = "POST_NUMBER_VOILATE_LEGAL_LENGTH_600";

    public const string STREET_IS_REQUIRED = "STREET_IS_REQUIRED";
    public const string STREET_VOILATE_LEGAL_LENGTH_600 = "STREET_VOILATE_LEGAL_LENGTH_600";
    public const string ADDITIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600 = "ADDITIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600";
    public const string ENTITTY_TYPE_IS_REQUIRED = "ENTITTY_TYPE_IS_REQUIRED";
    public const string UNION_NUMBER_ILLEGAL_OR_EXPIRED = "UNION_NUMBER_ILLEGAL_OR_EXPIRED";
    public const string USER_NAME_REQUIRED = "USER_NAME_REQUIRED";
    public const string MUST_VERIFY_OWNER_EMAIL_FIRST = "MUST_VERIFY_OWNER_EMAIL_FIRST";
    public const string USER_ID_NOT_VALID = "USER_ID_NOT_VALID";
    public const string MUST_APPROVE_FOR_ALL_CODITIONS = "MUST_APPROVE_FOR_ALL_CODITIONS";
    public const string FKRequestId_RQUIERD = "FKRequestId_is_required";
    public const string InvoiceNumber = "InvoiceNumber_is_required";
    public const string InvoiceAmount = "Amount_is_required";
    public const string MUST_BE_GREATER_THAN = "MUST_BE_GREATER_THAN";
    public const string NAMEAR_VOILATE_LEGAL_LENGTH_600 = "NAMEAR_VOILATE_LEGAL_LENGTH_600";
    public const string NAMEEN_VOILATE_LEGAL_LENGTH_600 = "NAMEEN_VOILATE_LEGAL_LENGTH_600";
    public const string SHORTNAME_VOILATE_LEGAL_LENGTH_200 = "SHORTNAME_VOILATE_LEGAL_LENGTH_200";
    public const string EMAIL_EXIST = "EMAIL_EXIST";
    public const string PHONE_EXIST = "PHONE_EXIST";
    public const string ACTIVITY_REGISTERED_IN_COMMERCIAL_REGISTER_IS_NOT_PERMITTED_FOR_THIS_TYPE_OF_ACCOUNT = "ACTIVITY_REGISTERED_IN_COMMERCIAL_REGISTER_IS_NOT_PERMITTED_FOR_THIS_TYPE_OF_ACCOUNT";
    public const string COMMERCIAL_REGISTER_NUMBER_IS_INVALID = "COMMERCIAL_REGISTER_NUMBER_IS_INVALID";
    public const string INACTIVE_COMMERCIAL_REGISTRY_LICENSE = "INACTIVE_COMMERCIAL_REGISTRY_LICENSE";
    public const string HOSTING_VENUE_EXHIBITION_CENTERS_ACTIVITY_NOT_REGISTERED = "HOSTING_VENUE_EXHIBITION_CENTERS_ACTIVITY_NOT_REGISTERED";
    public const string COMMERCIAL_REGISTRY_SERVICE_UNAVAILABLE = "COMMERCIAL_REGISTRY_SERVICE_UNAVAILABLE";


    #endregion

    #region Emara Report Error Keys
    public const string EMARA_REPORT_NO_RECIPIENTS = "EMARA_REPORT_NO_RECIPIENTS";
    #endregion

    #region Default error messages for fallback
    public static readonly Dictionary<string, string> DefaultTexts = new Dictionary<string, string>
    {
        //Generic Error Messages
        { ServiceUnavailable, "Service is unavailable." },
        { InternalServerError, "Internal server error." },
        { NotFound, "Resource not found." },
        { Conflict, "Resource already exists." },
        { RecordModifiedByAnotherUser, "This record was modified by another user. Please refresh and try again." },
        { DuplicateRecord, "The data can't be saved because another record already has the same value." },
        { BadRequest, "Bad request." },
        // Validation messages
        { InvalidId, "The provided ID is invalid." },
        { RequiredVersion, "Version is required to update the record." },
        { InvalidInput, "The provided input is invalid." },
        { RequiredInput, "The provided data missing one or more rquired inputs." },
        { InvalidPagingParams, "Invalid paging parameters provided." },
        { InvalidPageNumber, "Page number must be greater than 0." },
        { InvalidPageSize, "Page size must be between 1 and 1000." },
        { InvalidSortField, "The specified sort field is invalid." },
        { SerializationError, "An error occurred while processing the data." },
        { PasswordMinLength, "The password min length is 8 characters" },
        // Authentication Error
        { UserNameOrPasswordInvalid, "Username or password is incorrect." },
        { UserNotActive, "User is not active." },
        { WrongOtp, "Invalid OTP code." },
        { OtpExpired, "OTP session has expired." },
        { UserNameAlreadyExists, "Username is already registered." },
        {
            InvalidUserName,
            "Username is required, must not exceed 256 characters, and must contain only allowed characters."
        },
        { NationalIdAlreadyExists, "National ID is already registered." },
        { EmailAlreadyExists, "Email is already registered." },
        { InvalidRoles, "Invalid or missing role(s)" },
        { UserNotFound, "User not found." },
        { UserCreationFailed, "User Creation Failed Due to Internal Error" },
        { PasswordRequiresDigit, "The password must contain at least one digit (0-9)." },
        { PasswordRequiresLower, "The password must contain at least one lowercase letter (a-z)." },
        { PasswordRequiresUpper, "The password must contain at least one uppercase letter (A-Z)." },
        { PasswordRequiresSpecialCharacter, "The password must contain at least one special character." },
        { InvalidNationalId, "The ID number is not valid." },
        {
            RegistrationRoleNotConfigured,
            "Registration is unavailable because the applicant role is not set up. Please contact support."
        },
        { NoRefreshTokenFound, "No refresh token found." },
        { InvalidRefreshToken, "Invalid refresh token." },
        { RefreshTokenExpired, "Refresh token has expired." },
        { ForbiddenAccess, "You are not authorized to access this resource." },
        // Password Reset Messages
        { PasswordResetRateLimited, "Too many reset attempts. Please try again later." },
        { PasswordResetInvalidToken, "Invalid or expired reset link." },
        { PasswordResetTokenExpired, "Reset token has expired." },
        { PasswordResetFailed, "Password reset failed." },
        { PasswordResetUserNotFound, "User not found." },
        { PasswordResetUserNotActive, "User account is not active." },
        {
            PasswordResetLinkSent,
            "If the provided information matches our records, a password reset link will be sent to your email."
        },
        { ValidationFailed, "Validation failed for one or more fields." },
        { BadRequest_MissingParameter, "Required parameter is missing." },
        { BadRequest_InvalidArgument, "Invalid argument." },
        { Auth_AccessDenied, "Access denied." },
        { Server_NotImplemented, "Feature not implemented." },
        { Server_Timeout, "Request timeout." },
        { Server_InvalidOperation, "Invalid operation." },
        { Server_InternalError, "An internal server error occurred." },
        { Auth_ExternalError, "Login failed due to an internal error." },
        { Stored_ExternalError, "An internal server error occurred in stored." },
        // shared
        { PASSSWORD_VIOLATE_REGULAR_VALIDATION, "password violate regualr validation." },
        { PASSSWORD_IS_REQUIRED, "password required." },
        { EMAIL_NOT_EXIST, "email not exist." },
        { PASSSWORD_NOT_CORRECT, "password not correct." },
        { EMAIL_IS_REQUIRED, "email is required" },
        { PHONE_NOT_EXIST, "phone is required" },
        { PHONE_IS_REQUIRED, "PHONE_IS_REQUIRED" },
        { OTP_NOT_VALID, "OTP_NOT_VALID" },
        { MUST_WAIT_FIRST_INTERVAL_TO_SEND_ANOTHER_OTP, "must wait for first interval end." },
        { OTP_NOT_VERIFIED, "OTP not verified" },
        { PHONE_NOT_VALID, "phone not valid" },
        { COMFIRMED_PASSWORD_MUST_MATCH_PASSORD, "confirmed password must match password" },
        { COMMERCIAL_REGISTRY_NATIONAL_NUMBER_NOT_VALID, "Commercial registry national number not valid" },
        { ENTITY_TYPE_NOT_EXIST, "Entity type not exist" },
        { STATUS_NOT_EXIST, "Status type not exist" },
        { COMMERCIAL_REGISTRY_NATIONAL_NUMBER_IS_REQUIRED, "Commercial registry number is rquired" },
        { LINKED_ACCOUNT_NOT_REGISTERD, "Linked account not registerd yet." },
        { NO_CHANGES_DETECTED, "No changes were made." },
        { ATTACHMENT_IS_REQUIRED, "A supporting attachment is required." },
        { NATIONALITY_NOT_EXIST, "Nationality does not exist." },
        { ACCOUNT_DATA_TARGET_NOT_EXTERNAL_USER, "Only external user accounts can be updated from this screen." },
        { INAVLID_WEBSITE_URL, "Invalid website url" },
        { UNION_NUMBER_REQUIRED, "Union number is required." },
        { UNION_NUMBER_VIOLATE_MAX_LENGTH, "Union number must not exceed 20 characters" },
        { LINKED_ACCOUNT_FINIFHED, "LINKED_ACCOUNT_FINIFHED" },
        { SaudiMinistryCommerceService.NO_DATA_AVILABLE_FOR_ID, "NO_DATA_AVILABLE_FOR_ID" },
        {
            SaudiMinistryCommerceService.INVALID_COMMERCIAL_REGISTRY_NATIONAL_NUMBER,
            "INVALID_COMMERCIAL_REGISTRY_NATIONAL_NUMBER"
        },
        {
            COMMERCIAL_REGISTRY_NATIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600,
            "COMMERCIAL_REGISTRY_NATIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600"
        },
        { BUILDING_NUMBER_VOILATE_LEGAL_LENGTH_600, "BUILDING_NUMBER_VOILATE_LEGAL_LENGTH_600" },
        { WEBSITE_URL_VOILATE_LEGAL_LENGTH_600, "WEBSITE_URL_VOILATE_LEGAL_LENGTH_600" },
        { REGION_NAME_VOILATE_LEGAL_LENGTH_600, "REGION_NAME_VOILATE_LEGAL_LENGTH_600" },
        { REGION_NAME_IS_REQUIRED, "REGION_NAME_IS_REQUIRED" },
        { LICENCE_COUNTRY_NUMBER_IS_REQUIRED, "LICENCE_COUNTRY_NUMBER_IS_REQUIRED" },
        { LICENCE_COUNTRY_NUMBER_VOILATE_LEGAL_LENGTH_600, "LICENCE_COUNTRY_NUMBER_VOILATE_LEGAL_LENGTH_600" },
        { POST_NUMBER_IS_REQUIRED, "POST_NUMBER_IS_REQUIRED" },
        { POST_NUMBER_VOILATE_LEGAL_LENGTH_600, "POST_NUMBER_VOILATE_LEGAL_LENGTH_600" },
        { STREET_IS_REQUIRED, "STREET_IS_REQUIRED" },
        { STREET_VOILATE_LEGAL_LENGTH_600, "STREET_VOILATE_LEGAL_LENGTH_600" },
        { ENTITTY_TYPE_IS_REQUIRED, "ENTITTY_TYPE_IS_REQUIRED" },
        { UNION_NUMBER_ILLEGAL_OR_EXPIRED, "UNION_NUMBER_ILLEGAL_OR_EXPIRED" },
        {
            HOSTING_VENUE_EXHIBITION_CENTERS_ACTIVITY_NOT_REGISTERED,
            "The \"Centers, Exhibitions and Conferences\" classification requires activity 823006 (Operating exhibition and conference centers and facilities) in the commercial register."
        },
        {
            COMMERCIAL_REGISTRY_SERVICE_UNAVAILABLE,
            "The Ministry of Commerce commercial register service is currently unavailable. Please try again later."
        },
        { USER_NAME_REQUIRED, "USER_NAME_REQUIRED" },
        { LINKED_ACCOUNT_NOT_EXIST, "LINKED_ACCOUNT_NOT_EXIST" },
        { MUST_CHOSE_LINKED_ACCOUNT, "MUST_CHOSE_LINKED_ACCOUNT" },
        { MUST_VERIFY_OWNER_EMAIL_FIRST, "MUST_VERIFY_OWNER_EMAIL_FIRST" },
        { USER_ID_NOT_VALID, "USER_ID_NOT_VALID" },
        { MUST_APPROVE_FOR_ALL_CODITIONS, "MUST_APPROVE_FOR_ALL_CODITIONS" },
        { MUST_CHOSE_ONE_HALL_AT_LEAST, "MUST_CHOSE_ONE_HALL_AT_LEAST" },
        { HALL_ID_REQUIRED, "HALL_ID_REQUIRED" },
        { HALL_NOT_EXIST, "HALL_NOT_EXIST" },
        { NUMBER_OF_REGIONS_IS_REQUIRED, "NUMBER_OF_REGIONS_IS_REQUIRED" },
        { AMOUNT_OF_RENTED_AREA_IS_REQUIRED, "AMOUNT_OF_RENTED_AREA_IS_REQUIRED" },
        { REGION_ID_IS_REQUIRED, "REGION_ID_IS_REQUIRED" },
        { CITY_ID_IS_REQUIRED, "CITY_ID_IS_REQUIRED" },
        { LOCATION_CATEGORY_ID_IS_REQUIRED, "LOCATION_CATEGORY_ID_IS_REQUIRED" },
        { LOCATION_ID_IS_REQUIRED, "LOCATION_ID_IS_REQUIRED" },
        { HALL_IDS_IS_REQUIRED, "HALL_IDS_IS_REQUIRED" },
        { REGION_ID_NOT_EXIST, "REGION_ID_NOT_EXIST" },
        { LOCATION_ID_CATEGORY_NOT_EXIST, "LOCATION_ID_CATEGORY_NOT_EXIST" },
        { SERVICE_ID_IS_RQUIRED, "SERVICE_ID_IS_RQUIRED" },
        { ECONOMIC_SECTION_ID_IS_RQUIRED, "ECONOMIC_SECTION_ID_IS_RQUIRED" },
        { GROUP_ID_IS_REQUIRED, "GROUP_ID_IS_REQUIRED" },
        { CATEGORY_ID_IS_REQUIRED, "CATEGORY_ID_IS_REQUIRED" },
        { ACTIVE_PARTICIPANT_ID_IS_REQUIRED, "ACTIVE_PARTICIPANT_ID_IS_REQUIRED" },
        { ACTIVE_PARTICIPANT_NAME_CANNOT_VIOLATE_250_LENGTH, "ACTIVE_PARTICIPANT_NAME_CANNOT_VIOLATE_250_LENGTH" },
        { DESCRIPTION_IS_REQUIRED, "DESCRIPTION_IS_REQUIRED" },
        { DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS, "DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS" },
        { DESCRIPTION_CANNOT_EXCEED_250_CHARACTERS, "DESCRIPTION_CANNOT_EXCEED_250_CHARACTERS" },
        { LOCAL_ATTENDEES_NUMBER_IS_REQUIRED, "LOCAL_ATTENDEES_NUMBER_IS_REQUIRED" },
        { INTERNATIONAL_ATTENDEES_NUMBER_IS_REQUIRED, "INTERNATIONAL_ATTENDEES_NUMBER_IS_REQUIRED" },
        { ISSUE_DATE_GREGORIAN, "ISSUE_DATE_GREGORIAN" },
        { DUE_DATE_GREGORIAN_IS_REQUIRED, "DUE_DATE_GREGORIAN_IS_REQUIRED" },
        {
            DUE_DATE_GREGORIAN_MUST_BE_GREATER_THAN_ISSUE_DATE_GREGORIAN,
            "DUE_DATE_GREGORIAN_MUST_BE_GREATER_THAN_ISSUE_DATE_GREGORIAN"
        },
        { LEVEL_OF_MEDIA_COVERAG_IDS_REQUIRED, "LEVEL_OF_MEDIA_COVERAG_IDS_REQUIRED" },
        { ECONOMIC_SECTION_ID_NOT_EXIST, "ECONOMIC_SECTION_ID_NOT_EXIST" },
        { CATEGORY_ID_NOT_EXIST, "CATEGORY_ID_NOT_EXIST" },
        { GROUP_ID_NOT_EXIST, "GROUP_ID_NOT_EXIST" },
        { SERVICE_ID_NOT_EXIST, "SERVICE_ID_NOT_EXIST" },
        { LEVEL_OF_MEDIA_COVERAGE_ID_NOT_EXIST, "LEVEL_OF_MEDIA_COVERAGE_ID_NOT_EXIST" },
        { ACTIVE_PARTICIPANT_ID_NOT_EXIST, "ACTIVE_PARTICIPANT_ID_NOT_EXIST" },
        { IS_GOVERNMENT_AGENCY_IS_REQUIRED, "IS_GOVERNMENT_AGENCY_IS_REQUIRED" },
        { INSIDE_THE_KINGDOM_IS_REQUIRED, "INSIDE_THE_KINGDOM_IS_REQUIRED" },
        { UNIFIED_NUMBER_IS_REQUIRED, "UNIFIED_NUMBER_IS_REQUIRED" },
        { UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS, "UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS" },
        { ATTACHMENT_URL_CANNOT_EXCEED_400_CHARACTERS, "ATTACHMENT_URL_CANNOT_EXCEED_400_CHARACTERS" },
        { EVENT_MANAGER_ID_IS_REQUIRED, "EVENT_MANAGER_ID_IS_REQUIRED" },
        { EVENT_MANAGER_ID_NOT_EXIST, "EVENT_MANAGER_ID_NOT_EXIST" },
        { MEETING_NAME_EN_CANNOT_EXCEED_250_CHARACTERS, "MEETING_NAME_EN_CANNOT_EXCEED_250_CHARACTERS" },
        { MEETING_NAME_AR_CANNOT_EXCEED_250_CHARACTERS, "MEETING_NAME_AR_CANNOT_EXCEED_250_CHARACTERS" },
        { MEETING_SHORT_NAME_IS_REQUIRED, "MEETING_SHORT_NAME_IS_REQUIRED" },
        { MEETING_SHORT_NAME_CANNOT_EXCEED_100_CHARACTERS, "MEETING_SHORT_NAME_CANNOT_EXCEED_100_CHARACTERS" },
        { MEETING_ISSUE_APPOINTMENT_IS_REQUIRED, "MEETING_ISSUE_APPOINTMENT_IS_REQUIRED" },
        { MEETING_DUE_APPOINTMENT_IS_REQUIRED, "MEETING_DUE_APPOINTMENT_IS_REQUIRED" },
        {
            MEETING_DUE_APPOINTMENT_MUST_BE_GREATER_THAN_ISSUE_APPOINTMENT,
            "MEETING_DUE_APPOINTMENT_MUST_BE_GREATER_THAN_ISSUE_APPOINTMENT"
        },
        { MEETING_NAME_EN_REQUIRED, "English meeting name is required." },
        { MEETING_NAME_EN_TOO_LONG, "English meeting name cannot exceed 200 characters." },
        { MEETING_NAME_AR_REQUIRED, "Arabic meeting name is required." },
        { MEETING_NAME_AR_TOO_LONG, "Arabic meeting name cannot exceed 200 characters." },
        { MEETING_SHORT_NAME_REQUIRED, "Short name is required." },
        { MEETING_SHORT_NAME_TOO_LONG, "Short name cannot exceed 50 characters." },
        { MEETING_ISSUE_BEFORE_DUE, "Issue date must be before due date." },
        { MEETING_DUE_AFTER_NOW, "Due date must be in the future." },
        { INVALID_SERVICE_MODEL, "INVALID_SERVICE_MODEL" },
        { PHONE_NUMBER_VIOLATE_MAX_LENGTH_50, "PHONE_NUMBER_VIOLATE_MAX_LENGTH_50" },
        { EMAIL_VOILATE_MAX_LENGTH_50, "EMAIL_VOILATE_MAX_LENGTH_50" },
        { OFFICIAL_ASSIGNEE_NAME_VIOLATE_MAX_LENGTH_50, "OFFICIAL_ASSIGNEE_NAME_VIOLATE_MAX_LENGTH_50" },
        { OFFICIAL_ASSIGNEE_NAME_IS_REQUIRED, "OFFICIAL_ASSIGNEE_NAME_IS_REQUIRED" },
        { COMMERCIAL_ACTIVITY_NAME_VIOLATE_MAX_LENGTH_50, "COMMERCIAL_ACTIVITY_NAME_VIOLATE_MAX_LENGTH_50" },
        { COMMERCIAL_ACTIVITY_NAME_IS_REQUIRED, "COMMERCIAL_ACTIVITY_NAME_IS_REQUIRED" },
        { REQUEST_NUMBER_NOT_EXIST, "REQUEST_NUMBER_NOT_EXIST" },
        { REQUEST_NUMBER_IS_REQUIRED, "REQUEST_NUMBER_IS_REQUIRED" },
        { WORKSHOP_NOT_EXIST, "WORKSHOP_NOT_EXIST" },
        { EVENT_MANAGER_NOT_EXIST, "EVENT_MANAGER_NOT_EXIST" },
        { EVENT_MANAGER_NAME_IS_REQUIRED, "EVENT_MANAGER_NAME_IS_REQUIRED" },
        { EVENT_MANAGER_DOCUMENT_TYPE_ID_IS_REQUIRED, "EVENT_MANAGER_DOCUMENT_TYPE_ID_IS_REQUIRED" },
        { EVENT_MANAGER_DOCUMENT_NUMBER_IS_REQUIRED, "EVENT_MANAGER_DOCUMENT_NUMBER_IS_REQUIRED" },
        { EVENT_MANAGER_PHONE_NUMBER_IS_REQUIRED, "EVENT_MANAGER_PHONE_NUMBER_IS_REQUIRED" },
        { EVENT_MANAGER_REPLACEMEMNT_PHONE_NUMBER_IS_REQUIRED, "EVENT_MANAGER_REPLACEMEMNT_PHONE_NUMBER_IS_REQUIRED" },
        { EVENT_MANAGER_EMAIL_IS_REQUIRED, "EVENT_MANAGER_EMAIL_IS_REQUIRED" },
        { EVENT_MANAGER_EDUCATION_LEVEL_ID_IS_REQUIRED, "EVENT_MANAGER_EDUCATION_LEVEL_ID_IS_REQUIRED" },
        { EVENT_MANAGER_GANDER_ID_NOT_EXIST, "EVENT_MANAGER_GANDER_ID_NOT_EXIST" },
        { EVENT_MANAGER_DOCUMENT_TYPE_NOT_EXIST, "EVENT_MANAGER_DOCUMENT_TYPE_NOT_EXIST" },
        { EVENT_MANAGER_EDUCATION_LEVEL_NOT_EXIST, "EVENT_MANAGER_EDUCATION_LEVEL_NOT_EXIST" },
        { EVENT_MANAGER_NAME_VIOLATE_LENGTH_MAX_LENGTH_250, "EVENT_MANAGER_NAME_VIOLATE_LENGTH_MAX_LENGTH_250" },
        {
            CAN_NOT_PICK_REQUEST_BECAUSE_IT_WAS_PICKED_VIA_OTHER_HOSHER_ROLE_OR_YOU_PICKED_IT_TIME,
            "CAN_NOT_PICK_REQUEST_BECAUSE_IT_WAS_PICKED_VIA_OTHER_HOSHER_ROLE_OR_YOU_PICKED_IT_TIME"
        },
        { YOU_HAVE_NOT_ROLE_TO_PICK_REQUEST_FOR_MANAGER, "YOU_HAVE_NOT_ROLE_TO_PICK_REQUEST_FOR_MANAGER" },
        { ATTACHEMENT_URL_CANNOT_EXCEED_250_CHARACTERS, "ATTACHEMENT_URL_CANNOT_EXCEED_250_CHARACTERS" },
        { DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS, "DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS" },
        { SERVICE_ATTACHMENT_URL_NOT_EXIST, "SERVICE_ATTACHMENT_URL_NOT_EXIST" },
        { MEETING_ISSUE_AFTER_NOW, "MEETING_ISSUE_AFTER_NOW" },
        { YOU_NOT_ASSIGN_FOR_THIS_REQUEST, "You can't take decision for this request because this" },
        { YOUR_ROLE_CAN_NOT_DECIDE_ON_THIS_STEP, "Your role can't take a decision on the request's current step." },
        { CAN_NOT_UDPATE_RQEUEST, "You can't update your request because it under employee review now" },
        { WORKSHOP_MODIFICAITION_NOT_EXIST, "WORKSHOP_MODIFICAITION_NOT_EXIST" },
        { INTERNSHIP_MODIFICAITION_NOT_EXIST, "INTERNSHIP_MODIFICAITION_NOT_EXIST" },
        {
            Guarantee_Request_ModificationOrCancellation_NotAllowed_ForCancelledOrRejected,
            "Can't add modification or cancellation request for cancelled & rejected request."
        },
        { Guarantee_Request_Modification_LimitExceeded, "Can't add more two modification request for same request." },
        { Guarantee_Request_Cancellation_LimitExceeded, "Can't add more two cancellation request for same request." },
        {
            Guarantee_Request_Modification_NotAllowed_InProgressExists,
            "Can't add more requests because you have inprogress modification or cancellation request."
        },
        {
            Guarantee_Request_CANCELLATION_NotAllowed_InProgressExists,
            "Can't add more requests because you have inprogress cancellation request."
        },
        { SPEAKER_NOT_FOUND, "SPEAKER_NOT_FOUND" },
        { HEADQUARTER_NOT_FOUND, "HEADQUARTER_NOT_FOUND" },
        { GOVERNMENTAL_NOT_FOUND, "GOVERNMENTAL_NOT_FOUND" },
        { B100_AFATH_THERE_IS_ACTIVE_TRX, "There is an active transaction" },
        { EMAIL_EXIST, "EMAIL_EXIST" },
        { PHONE_EXIST, "PHONE_EXIST" },
        { INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE, "INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE" },
        {
            INVOICE_NOT_VALID_FOR_RENEWAL,
            "This invoice can't be renewed: its request is not closed for an expired payment invoice, or it is not the latest unpaid invoice of the request."
        },
        { CAN_NOT_PAY_FOR_NOT_OWNED_REQUEST, "CAN_NOT_PAY_FOR_NOT_OWNED_REQUEST" },
        { SaudiMinistryCommerceService.INACTIVE_COMMERCIAL_REGISTRY_LICENSE, "INACTIVE_COMMERCIAL_REGISTRY_LICENSE" },
        {
            CAN_NOT_APPLY_VISA_REQUEST_BEFORE_REQUEST_LICENSE_ISSUED,
            "Can't apply for visa request because main request is not licensed."
        },
        {
            CAN_NOT_APPLY_VISA_REQUEST_BECAUSE_MAIN_REQUEST_STILL_HAVE_INPROGRESS_CANCELLATION_OR_MODIFICATION_REQUEST,
            "Can't apply for visa request because main request still have in progress modification or cancellation request  "
        },
        {
            CAN_NOT_APPLY_VISA_REQUEST_AFTER_MAIN_REQUEST_START_DATE,
            "Can't apply for visa request because the main request start date has already started."
        },
        { NATIONAL_ID_NOT_REGISTERD, "NATIONAL_ID_NOT_REGISTERD" },
        { EMARA_REPORT_NO_RECIPIENTS, "The Emara report has no recipients configured (EmaraReport:Recipients)." },
    };
    #endregion


    #region  Error Keys of shared enetities for validation ( AboutUs, etc.)

    public const string ADDRESS_IS_REQUIRED = "ADDRESS_IS_REQUIRED";
    public const string ADDRESS_CANNOT_EXCEED_250_CHARACTERS = "ADDRESS_CANNOT_EXCEED_250_CHARACTERS";
    public const string ARABIC_ADDRESS_IS_REQUIRED = "ARABIC_ADDRESS_IS_REQUIRED";
    public const string ARABIC_ADDRESS_CANNOT_EXCEED_250_CHARACTERS = "ARABIC_ADDRESS_CANNOT_EXCEED_250_CHARACTERS";
    public const string DESCRIPTION_IS_REQUIRED = "DESCRIPTION_IS_REQUIRED";
    public const string Not_IS_REQUIRED = "Not_IS_REQUIRED";
    public const string EditReason_IS_REQUIRED = "EditReason_IS_REQUIRED";
    public const string DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS = "DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS";
    public const string ARABIC_DESCRIPTION_IS_REQUIRED = "ARABIC_DESCRIPTION_IS_REQUIRED";
    public const string ARABIC_DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS =
        "ARABIC_DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS";
    public const string COMMERCIAL_REGISTRY_NATIONAL_NUMBER_NOT_VALID = "COMMERCIAL_REGISTRY_NATIONAL_NUMBER_NOT_VALID";
    public const string ENTITY_TYPE_NOT_EXIST = "ENTITY_TYPE_NOT_EXIST";
    public const string STATUS_NOT_EXIST = "STATUS_NOT_EXIST";

    #endregion

    #region Accounts
    public const string HALL_ID_REQUIRED = "HALL_ID_REQUIRED";
    public const string HALL_NOT_EXIST = "HALL_NOT_EXIST";
    public const string MUST_CHOSE_ONE_HALL_AT_LEAST = "MUST_CHOSE_ONE_HALL_AT_LEAST";
    public const string EVENT_MANAGER_NOT_EXIST = "EVENT_MANAGER_NOT_EXIST";
    public const string EVENT_MANAGER_NAME_IS_REQUIRED = "EVENT_MANAGER_NAME_IS_REQUIRED";
    public const string EVENT_MANAGER_DOCUMENT_TYPE_ID_IS_REQUIRED = "EVENT_MANAGER_DOCUMENT_TYPE_ID_IS_REQUIRED";
    public const string EVENT_MANAGER_DOCUMENT_NUMBER_IS_REQUIRED = "EVENT_MANAGER_DOCUMENT_NUMBER_IS_REQUIRED";
    public const string EVENT_MANAGER_PHONE_NUMBER_IS_REQUIRED = "EVENT_MANAGER_PHONE_NUMBER_IS_REQUIRED";
    public const string EVENT_MANAGER_REPLACEMEMNT_PHONE_NUMBER_IS_REQUIRED =
        "EVENT_MANAGER_REPLACEMEMNT_PHONE_NUMBER_IS_REQUIRED";
    public const string EVENT_MANAGER_EMAIL_IS_REQUIRED = "EVENT_MANAGER_EMAIL_IS_REQUIRED";
    public const string EVENT_MANAGER_EDUCATION_LEVEL_ID_IS_REQUIRED = "EVENT_MANAGER_EDUCATION_LEVEL_ID_IS_REQUIRED";
    public const string EVENT_MANAGER_EDUCATION_LEVEL_NOT_EXIST = "EVENT_MANAGER_EDUCATION_LEVEL_NOT_EXIST";
    public const string EVENT_MANAGER_GANDER_ID_NOT_EXIST = "EVENT_MANAGER_GANDER_NOT_EXIST";
    public const string EVENT_MANAGER_DOCUMENT_TYPE_NOT_EXIST = "EVENT_MANAGER_DOCUMENT_TYPE_NOT_EXIST";
    public const string EVENT_MANAGER_NAME_VIOLATE_LENGTH_MAX_LENGTH_250 =
        "EVENT_MANAGER_NAME_VIOLATE_LENGTH_MAX_LENGTH_250";
    public const string SPEAKER_NOT_FOUND = "SPEAKER_NOT_FOUND";
    public const string HEADQUARTER_NOT_FOUND = "HEADQUARTER_NOT_FOUND";
    public const string CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE = "CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE";
    public const string GOVERNMENTAL_NOT_FOUND = "GOVERNMENTAL_NOT_FOUND";
    #endregion

    #region Services
    public const string WORKSHOP_MODIFICAITION_NOT_EXIST = "WORKSHOP_MODIFICAITION_NOT_EXIST";
    public const string GATHERING_MODIFICAITION_NOT_EXIST = "GATHERING_MODIFICAITION_NOT_EXIST";
    public const string INTERNSHIP_MODIFICAITION_NOT_EXIST = "INTERNSHIP_MODIFICAITION_NOT_EXIST";
    public const string CAN_NOT_UDPATE_RQEUEST = "CAN_NOT_UDPATE_RQEUEST";
    public const string YOU_NOT_ASSIGN_FOR_THIS_REQUEST = "YOU_NOT_ASSIGN_FOR_THIS_REQUEST";
    public const string YOUR_ROLE_CAN_NOT_DECIDE_ON_THIS_STEP = "YOUR_ROLE_CAN_NOT_DECIDE_ON_THIS_STEP";
    public const string NUMBER_OF_REGIONS_IS_REQUIRED = "NUMBER_OF_REGIONS_IS_REQUIRED";
    public const string CANCELLATIONREASON_ISREQUERED = "RESONE_IS_REQUIRED";
    public const string AMOUNT_OF_RENTED_AREA_IS_REQUIRED = "AMOUNT_OF_RENTED_AREA_IS_REQUIRED";
    public const string REGION_ID_IS_REQUIRED = "REGION_IS_REQUIRED";
    public const string CITY_ID_IS_REQUIRED = "CITY_ID_IS_REQUIRED";
    public const string LOCATION_CATEGORY_ID_IS_REQUIRED = "LOCATION_CATEGORY_ID_IS_REQUIRED";
    public const string LOCATION_ID_IS_REQUIRED = "LOCATION_ID_IS_REQUIRED";
    public const string HALL_IDS_IS_REQUIRED = "HALL_IDS_IS_REQUIRED";
    public const string CITY_ID_NOT_EXIST = "CITY_ID_NOT_EXIST";
    public const string REGION_ID_NOT_EXIST = "REGION_ID_NOT_EXIST";
    public const string LOCATION_ID_CATEGORY_NOT_EXIST = "LOCATION_ID_CATEGORY_NOT_EXIST";
    public const string SERVICE_ID_IS_RQUIRED = "SERVICE_ID_IS_RQUIRED";
    public const string ECONOMIC_SECTION_ID_IS_RQUIRED = "ECONOMIC_SECTION_ID_IS_RQUIRED";
    public const string GROUP_ID_IS_REQUIRED = "GROUP_ID_IS_REQUIRED";
    public const string CATEGORY_ID_IS_REQUIRED = "CATEGORY_ID_IS_REQUIRED";
    public const string ACTIVE_PARTICIPANT_ID_IS_REQUIRED = "ACTIVE_PARTICIPANT_ID_IS_REQUIRED";
    public const string ACTIVE_PARTICIPANT_NAME_CANNOT_VIOLATE_250_LENGTH =
        "ACTIVE_PARTICIPANT_NAME_CANNOT_VIOLATE_250_LENGTH";
    public const string DESCRIPTION_CANNOT_EXCEED_250_CHARACTERS = "DESCRIPTION_CANNOT_EXCEED_250_CHARACTERS";
    public const string LOCAL_ATTENDEES_NUMBER_IS_REQUIRED = "LOCAL_ATTENDEES_NUMBER_IS_REQUIRED";
    public const string INTERNATIONAL_ATTENDEES_NUMBER_IS_REQUIRED = "INTERNATIONAL_ATTENDEES_NUMBER_IS_REQUIRED";
    public const string ISSUE_DATE_GREGORIAN = "ISSUE_DATE_GREGORIAN";
    public const string DUE_DATE_GREGORIAN_IS_REQUIRED = "DUE_DATE_GREGORIAN_IS_REQUIRED";
    public const string DUE_DATE_GREGORIAN_MUST_BE_GREATER_THAN_ISSUE_DATE_GREGORIAN =
        "DUE_DATE_GREGORIAN_MUST_BE_GREATER_THAN_ISSUE_DATE_GREGORIAN";
    public const string LEVEL_OF_MEDIA_COVERAG_IDS_REQUIRED = "LEVEL_OF_MEDIA_COVERAG_IDS_REQUIRED";
    public const string ECONOMIC_SECTION_ID_NOT_EXIST = "ECONOMIC_SECTION_ID_NOT_EXIST";
    public const string CATEGORY_ID_NOT_EXIST = "CATEGORY_ID_NOT_EXIST";
    public const string GROUP_ID_NOT_EXIST = "GROUP_ID_NOT_EXIST";
    public const string SERVICE_ID_NOT_EXIST = "SERVICE_ID_NOT_EXIST";
    public const string LEVEL_OF_MEDIA_COVERAGE_ID_NOT_EXIST = "LEVEL_OF_MEDIA_COVERAGE_ID_NOT_EXIST";
    public const string ACTIVE_PARTICIPANT_ID_NOT_EXIST = "ACTIVE_PARTICIPANT_ID_NOT_EXIST";
    public const string IS_GOVERNMENT_AGENCY_IS_REQUIRED = "IS_GOVERNMENT_AGENCY_IS_REQUIRED";
    public const string INSIDE_THE_KINGDOM_IS_REQUIRED = "INSIDE_THE_KINGDOM_IS_REQUIRED";
    public const string UNIFIED_NUMBER_IS_REQUIRED = "UNIFIED_NUMBER_IS_REQUIRED";
    public const string UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS = "UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS";
    public const string ATTACHMENT_URL_CANNOT_EXCEED_400_CHARACTERS = "ATTACHMENT_URL_CANNOT_EXCEED_400_CHARACTERS";
    public const string EVENT_MANAGER_ID_IS_REQUIRED = "EVENT_MANAGER_ID_IS_REQUIRED";
    public const string EVENT_MANAGER_ID_NOT_EXIST = "EVENT_MANAGER_ID_NOT_EXIST";
    public const string MEETING_NAME_EN_CANNOT_EXCEED_250_CHARACTERS = "MEETING_NAME_EN_CANNOT_EXCEED_250_CHARACTERS";
    public const string MEETING_NAME_AR_CANNOT_EXCEED_250_CHARACTERS = "MEETING_NAME_AR_CANNOT_EXCEED_250_CHARACTERS";
    public const string MEETING_SHORT_NAME_IS_REQUIRED = "MEETING_SHORT_NAME_IS_REQUIRED";
    public const string MEETING_SHORT_NAME_CANNOT_EXCEED_100_CHARACTERS =
        "MEETING_SHORT_NAME_CANNOT_EXCEED_100_CHARACTERS";
    public const string MEETING_ISSUE_APPOINTMENT_IS_REQUIRED = "MEETING_ISSUE_APPOINTMENT_IS_REQUIRED";
    public const string MEETING_DUE_APPOINTMENT_IS_REQUIRED = "MEETING_DUE_APPOINTMENT_IS_REQUIRED";
    public const string MEETING_DUE_APPOINTMENT_MUST_BE_GREATER_THAN_ISSUE_APPOINTMENT =
        "MEETING_DUE_APPOINTMENT_MUST_BE_GREATER_THAN_ISSUE_APPOINTMENT";
    public const string MEETING_NAME_EN_REQUIRED = "MEETING_NAME_EN_REQUIRED";
    public const string MEETING_NAME_EN_TOO_LONG = "MEETING_NAME_EN_TOO_LONG";
    public const string MEETING_NAME_AR_REQUIRED = "MEETING_NAME_AR_REQUIRED";
    public const string MEETING_NAME_AR_TOO_LONG = "MEETING_NAME_AR_TOO_LONG";
    public const string MEETING_SHORT_NAME_REQUIRED = "MEETING_SHORT_NAME_REQUIRED";
    public const string MEETING_SHORT_NAME_TOO_LONG = "MEETING_SHORT_NAME_TOO_LONG";
    public const string MEETING_ISSUE_BEFORE_DUE = "MEETING_ISSUE_BEFORE_DUE";
    public const string MEETING_DUE_AFTER_NOW = "MEETING_DUE_AFTER_NOW";
    public const string MEETING_ISSUE_AFTER_NOW = "MEETING_ISSUE_AFTER_NOW";
    public const string INVALID_SERVICE_MODEL = "INVALID_SERVICE_MODEL";
    public const string PHONE_NUMBER_VIOLATE_MAX_LENGTH_50 = "PHONE_NUMBER_VIOLATE_MAX_LENGTH_50";
    public const string EMAIL_VOILATE_MAX_LENGTH_50 = "EMAIL_VOILATE_MAX_LENGTH_50";
    public const string OFFICIAL_ASSIGNEE_NAME_VIOLATE_MAX_LENGTH_50 = "OFFICIAL_ASSIGNEE_NAME_VIOLATE_MAX_LENGTH_50";
    public const string OFFICIAL_ASSIGNEE_NAME_IS_REQUIRED = "OFFICIAL_ASSIGNEE_NAME_IS_REQUIRED";
    public const string COMMERCIAL_ACTIVITY_NAME_VIOLATE_MAX_LENGTH_50 =
        "COMMERCIAL_ACTIVITY_NAME_VIOLATE_MAX_LENGTH_50";
    public const string COMMERCIAL_ACTIVITY_NAME_IS_REQUIRED = "COMMERCIAL_ACTIVITY_NAME_IS_REQUIRED";
    public const string REQUEST_NUMBER_NOT_EXIST = "REQUEST_NUMBER_NOT_EXIST";
    public const string REQUEST_NUMBER_IS_REQUIRED = "REQUEST_NUMBER_IS_REQUIRED";
    public const string WORKSHOP_NOT_EXIST = "WORKSHOP_NOT_EXIST";
    public const string GATHERING_NOT_EXIST = "GATHERING_NOT_EXIST";
    public const string CAN_NOT_PICK_REQUEST_BECAUSE_IT_WAS_PICKED_VIA_OTHER_HOSHER_ROLE_OR_YOU_PICKED_IT_TIME =
        "CAN_NOT_PICK_REQUEST_BECAUSE_IT_WAS_PICKED_VIA_OTHER_HOSHER_ROLE_OR_YOU_PICKED_IT_TIME";
    public const string YOU_HAVE_NOT_ROLE_TO_PICK_REQUEST_FOR_MANAGER = "YOU_HAVE_NOT_ROLE_TO_PICK_REQUEST_FOR_MANAGER";
    public const string SERVICE_ATTACHMENT_URL_NOT_EXIST = "SERVICE_ATTACHMENT_URL_NOT_EXIST";
    public const string INTERNSHIP_TYPE_ID_NOT_EXIST = "INTERNSHIP_TYPE_ID_NOT_EXIST";
    public const string Guarantee_Request_ModificationOrCancellation_NotAllowed_ForCancelledOrRejected =
        "Guarantee_Request_ModificationOrCancellation_NotAllowed_ForCancelledOrRejected";
    public const string Guarantee_Request_Modification_LimitExceeded = "Guarantee_Request_Modification_LimitExceeded";
    public const string Guarantee_Request_Cancellation_LimitExceeded = "Guarantee_Request_Cancellation_LimitExceeded";
    public const string Guarantee_Request_Modification_NotAllowed_InProgressExists =
        "Guarantee_Request_Modification_NotAllowed_InProgressExists";
    public const string Guarantee_Request_CANCELLATION_NotAllowed_InProgressExists =
        "Guarantee_Request_CANCELLATION_NotAllowed_InProgressExists";
    public const string CAN_NOT_PAY_FOR_NOT_OWNED_REQUEST = "CAN_NOT_PAY_FOR_NOT_OWNED_REQUEST";
    public const string INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE = "INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE";
    public const string INVOICE_NOT_VALID_FOR_RENEWAL = "INVOICE_NOT_VALID_FOR_RENEWAL";
    public const string CAN_NOT_APPLY_VISA_REQUEST_BEFORE_REQUEST_LICENSE_ISSUED =
        "CAN_NOT_APPLY_VISA_REQUEST_BEFORE_REQUEST_LICENSE_ISSUED";
    public const string CAN_NOT_APPLY_VISA_REQUEST_BECAUSE_MAIN_REQUEST_STILL_HAVE_INPROGRESS_CANCELLATION_OR_MODIFICATION_REQUEST =
        "CAN_NOT_APPLY_VISA_REQUEST_BECAUSE_MAIN_REQUEST_STILL_HAVE_INPROGRESS_CANCELLATION_OR_MODIFICATION_REQUEST";
    public const string CAN_NOT_APPLY_VISA_REQUEST_AFTER_MAIN_REQUEST_START_DATE =
        "CAN_NOT_APPLY_VISA_REQUEST_AFTER_MAIN_REQUEST_START_DATE";
    #region Exhbition
    public const string EXHBITION_LOCAL_ATTENDEES_NUMBER_SHOULF_BE_BETWEEN_501_TO_1000 =
        "EXHBITION_LOCAL_ATTENDEES_NUMBER_SHOULF_BE_BETWEEN_501_TO_1000";
    public const string EXHBITION_INTERNATIONAL_ATTENDEES_NUMBER_SHOULF_BE_BETWEEN_40_TO_1000 =
        "EXHBITION_INTERNATIONAL_ATTENDEES_NUMBER_SHOULF_BE_BETWEEN_40_TO_1000";
    public const string MUST_BE_BETWEEN_RANGE = "MUST_BE_BETWEEN_{0}_AND_{1}.";
    public const string ATTACHEMENT_URL_CANNOT_EXCEED_250_CHARACTERS = "ATTACHEMENT_URL_CANNOT_EXCEED_250_CHARACTERS";
    public const string DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS = "DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS";

    #region Informative
    public const string PRODUCT_SERVICE_TYPE_MUST_BE_LESS_THAN_OR_EQUAL_7 =
        "PRODUCT_SERVICE_TYPE_MUST_BE_LESS_THAN_OR_EQUAL_7";
    public const string DUE_DATE_MUST_BE_GREATER_THAN_ISSUE_DATE = "DUE_DATE_MUST_BE_GREATER_THAN_ISSUE_DATE";
    public const string TOTAL_HALL_CAPACITY_MUST_BE_GREATER_THAN_OR_EQUAL_LOCAL_AND_INTERNATIONAL_VISITORS =
        "TOTAL_HALL_CAPACITY_MUST_BE_GREATER_THAN_OR_EQUAL_LOCAL_AND_INTERNATIONAL_VISITORS";
    #endregion

    #endregion


    #endregion

    public static string GetDefaultMessage(string messageKey)
    {
        return DefaultTexts.TryGetValue(messageKey, out var message) ? message : messageKey;
    }
}
