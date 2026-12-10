namespace core.Enum;

public static class Enum
{
    public enum MAIN_ENUM
    {
        GENGER = 1,
        MARITAL_STATUS = 2,
        FEEDBACK_PAGE = 3,
        POSITIVE_FEEDBACK = 4,
        NEGATIVE_FEEDBACK = 5,
        SURVEY_QUESTIONS_ANSWERS = 6,
    }

    public enum ENUM_VALUE
    {
        FIRST_ANSWER = 23,
        SECOND_ANSWER = 24,
        THIRD_ANSWER = 25,
    }

    public enum MESSAGE_TYPE
    {
        MEDIA_CENTER = 1,
        MAIL_AND_SUBSCRIPTIONS = 2,
        EVENT = 3,
        SUPPORT_AND_HELP_CENTER = 4,
        CHANGE_PASSWORD = 5,
        JOBS = 6,
        ELECTRONIC_SERVICES = 7,
        USAGE_POLICY = 8,
        SEND_PASSWORD = 10,
        VERIFY_EMAIL = 11,
        VERIFY_PHONENUMBER = 12,
        REGISTER = 13,
    }

    public enum OTP_TYPE
    {
        EMAIL,
        PHONE,
    }

    public enum AuthenticationProvider
    {
        External,
        ActiveDirectly,
        Azure,
    }

    public enum ServiceType
    {
        Gathering = 4,
        Workshop = 5,
        Internship = 6,
        Lecture = 7,
        Exhibition = 2,
        Informative = 12,
        Awareness = 11,
        Auction = 10,

        //VisualArts = 9,
        Commercial = 8,
        Consumptive = 9,
        Employment = 14,
        Charitable = 13,
        Conference = 16,
        AccompanyingCommercial = 15,
        Forum = 17,
        Seminar = 18,
        AccompanyingConsumptive = 19,

        //Trade = 8,
        VisaAttestationRequest = 20,
    }

    /// <summary>
    ///  Before any edit or change to these statuses, please consult with the business team.
    ///  Make sure your changes will not break any existing workflows (flowable).
    ///  Writer: "Ahmed Adel Basha"
    /// </summary>
    public enum ApplicationRequestStatus
    {
        /// <summary>
        /// قيد المراجعة
        /// </summary>
        UnderProcessing = 2,

        /// <summary>
        /// بانتظار استكمال المتطلبات
        /// </summary>
        PendingCompletionOfRequirements = 3,

        /// <summary>
        /// بانتظار دفع الفاتورة
        /// </summary>
        PendingInvoicePayment = 4,

        /// <summary>
        /// تم اصدار الترخيص
        /// </summary>
        LicenseIssued = 5,

        /// <summary>
        /// طلب مغلق لانتهاء فاتورة السداد
        /// </summary>
        RequestClosedPaymentInvoiceExpired = 6,

        /// <summary>
        /// حالة الرفض
        /// </summary>
        RequestRejected = 7,

        AwaitingForAttachCivilDefense = 8,

        /// <summary>
        ///  بانتظار الانتقاء ن خلال احد المسؤولين
        /// </summary>
        PendingRequestSelection = 9,

        /// <summary>
        /// بانتظار قرار المسؤول
        /// </summary>
        AwaitingLicenseEmployeeDecision = 10,

        /// <summary>
        ///بانتظار قرار مدير التراخيص
        /// </summary>
        AwaitingLicensingManagerDecision = 11,

        ReturnedAfterModification = 15,

        /// <summary>
        /// بانتظار قرار المدير العام
        /// </summary>
        AwaitingGeneralManagerDecision = 12,

        /// <summary>
        /// طلب ملغي
        /// </summary>
        CanceledRequest = 19,

        /// <summary>
        ///  حالة المسودة
        /// </summary>
        Draft = 20,

        /// <summary>
        ///الارجاع لمقدم الطلب وبانتظار التعديلات
        /// </summary>
        AwaitingForApplicantEditAfterReturn = 21,

        /// <summary>
        /// معاد للتعديل لموظف التراخيص
        /// </summary>
        ReturnedForModification = 26,

        AwaitingForPreviewCivilDefense = 27,

        AwaitingForReAttachCivilDefense = 28,

        Certified = 30,

        /// <summary>
        /// معاد للتعديل لمدير التراخيص
        /// </summary>
        ReturnedForModificationToManager = 31,
    }

    public enum ApplicationProcessType
    {
        New = 44,
        Modification = 45,
        Cancellation = 46,
        VisaAttestation = 89,
    }

    public enum RequestProcessType
    {
        New = 44,
        ModificationRequest = 45,
        CancellationRequest = 46,
        VisaAttestationRequest = 89,
    }

    public enum Decision
    {
        Approve,
        Reject,
        ReturnToApplicant,
        Pick,
        ReturnToEmployee,
    }

    public enum ForcedReviewLevel
    {
        LicenseEmployee,
        LicenseManager,
        GeneralManager,
    }

    public enum ApplicationStatusEnum
    {
        UnderProcessing = 2, // قيد الدراسة
        PendingCompletionOfRequirements = 3, // بانتظار استكمال المتطلبات
        PendingInvoicePayment = 4, // بانتظار سداد الفاتورة
        LicenseIssued = 5, // تم إصدار الترخيص
        RequestClosedPaymentInvoiceExpired = 6, // طلب مغلق لانتهاء فاتورة السداد
        RequestRejected = 7, // طلب مرفوض

        PendingAttachmentOfCivilDefenseLicense = 8, // بانتظار ارفاق رخصة الدفاع المدني

        PendingRequestSelection = 9, // بانتظار انتقاء الطلب
        AwaitingResponsibleDecision = 10, // بانتظار قرار المسئول
        AwaitingManagerDecision = 11, // بانتظار قرار المدير
        AwaitingGeneralManagerDecision = 12, // بانتظار قرار المدير العام
        ReturnedAfterCompletingRequirements = 13, // معاد بعد استكمال المتطلبات
        AwaitingModification = 14, // بانتظار التعديل
        ReturnedAfterModification = 15, // معاد بعد التعديل
        CanceledRequest = 19, // معاد بعد التعديل
        ReturnedForModification = 26, // معاد بعد التعديل
        AwaitingLicensingOfficialToReviewCivilDefenseRequirements = 27,
        ReturnedAfterApplicantCorrectTheCivilDefenseRequirements = 29,
        AwaitingForAttachCivilDefense = 8,
        ReturnedForModificationToManager = 31,

        //WaitingForLinked = 16,     // بانتظار الاعتماد
        //LinkedAccount = 17,        // حساب مرتبط
        //CanceledAccount = 18,      // حساب ملغى
        //CanceledRequest = 19,      // طلب ملغى
        //Draft = 20,                // مسودة
    }

    /// <summary>
    /// Maps to each notification template row from the SCEGA Excel specification.
    /// Values correspond to Excel row numbers for traceability.
    /// </summary>
    public enum NotificationTemplateType
    {
        LicenseUpdateCancelRejected = 2,
        AccountActivation = 3,
        AfterEventEndDateFiveDays = 4,
        DataUpdateApproved = 5,
        BeforeEventStartDate90Days = 6,
        BillGenerated = 7,
        AccountBlocked = 8,
        CancelUpdateCancel = 9,
        CivilDefenseLicenseAttached = 10,
        CivilDefenseBeforeStartDate10Days = 11,
        ConferenceFinalApprovalRejectedByLicensingOfficial = 12,
        ConferenceFinalApprovalRejectedByOperationManager = 13,
        ConfirmEventReportSubmission = 14,
        PostEventReportSubmitted = 15,
        ReturnedForModificationDecision = 16,
        EventReportClosedSuccessfully = 17,
        EventReportUpdatedSuccessfully = 18,
        FeesPaid = 19,
        FillPostEventReport = 20,
        FillConfirmEventReport = 21,
        FinalApprovalLicenseReady = 22,
        FinalApprovalRejected = 23,
        FinalApprovalRequestCreated = 24,
        FiveDaysPassedPostEventReport = 25,
        InitialApprovalAccepted = 26,
        InitialApprovalRejected = 27,
        LicenseIssuedForRequest = 28,
        LicenseCancelUpdatePendingDecision = 29,
        LicenseGenerated = 30,
        LicenseGeneratedForInvestor = 31,
        LicenseGeneratedForOwner = 32,
        LicenseCanceledSuccessfully = 33,
        LicenseRejectedCivilDefense = 34,
        LicenseRejectedByHotel = 35,
        LicenseRejectedByLicensingOfficial = 36,
        LicenseRejectedByOperationManager = 37,
        LicenseUpdatedSuccessfully = 38,
        PayFeesForCancellation = 39,
        ReCreateEventReport = 40,
        RejectedFirstTime = 41,
        RejectedSecondTime = 42,
        RequestApprovedByExecutiveManager = 43,
        RequestApprovedFromHost = 44,
        RequestClosedCivilDefenseNotAttached = 45,
        RequestClosedByLicensingOfficial = 46,
        RequestCreated = 47,
        RequestCreatedCommoditiesPermanentConference = 48,
        RequestCreatedCommoditiesTemporary = 49,
        RequestCreatedSuccessfully = 50,
        RequestDocumentsCompletionApproved = 51,
        RequestDocumentsCompletionRejected = 52,
        DataUpdateReceived = 53,
        RequestRejected = 54,
        RequestRejectedByExecutiveManager = 55,
        RequestPayment = 56,
        RequestPendingOnCustomerUpdate = 57,
        RequestRejectedByOrganizer = 58,
        RequestUpdated = 59,
        RequestUpdatedSuccessfully = 60,
        ReturnedBackToCustomer = 61,
        SubmitFinalApprovalBefore1Month = 62,
        LicenseCancelUpdateSuccessful = 63,
        LicenseCancelledAutomatically = 64,
        RequestCancelledAutomatically = 65,
        PayFeesFinalApproval = 66,
        PayFeesInitialApproval = 67,
        AccountUnblocked = 68,
        UpdateRequest = 69,
        UpdateEventReport = 70,
        BlockedForUnfillingConfirmEventReport = 71,
        BlockedForUnfillingPostEventReport = 72,
        PayPenaltyFeesNotSubmittingFinalApproval = 73,
        ConferenceTradingFinalApprovalLicenseGenerated = 74,
        ConferenceTradingSubmitFinalLicenseForm = 75,
        ConferenceForumsInitialApprovalUpdated = 76,
        TradingRequestCancelledAutomatically = 77,
        TradingDocumentsCompletionNotApproved = 78,

        // Special: CapabilitiesHeadquarter partner notification (not from Excel)
        CapabilitiesHeadquarterHosting = 100,
    }

    public enum LinkedAccountStatus
    {
        WaitingForLinked = 16,
        LinkedAccount = 17,
        CanceledAccount = 18,
        PendingInvoicePayment = 4,
        PendingCompletionOfRequirements = 3,
    }

    /// <summary>
    /// طريقة البحث عن الفاتورة في شاشة تمديد فاتورة منتهية
    /// </summary>
    public enum ExpiredInvoiceSearchBy
    {
        /// <summary>
        /// رقم طلب ربط حساب
        /// </summary>
        LinkedAccountRequestNumber = 1,

        // البحث برقم طلب الخدمة موقوف مؤقتاً
        //// <summary>
        //// رقم طلب خدمة
        //// </summary>
        //ServiceRequestNumber = 2,

        /// <summary>
        /// رقم الفاتورة
        /// </summary>
        InvoiceNumber = 3,
    }

    public enum FlowableMessage
    {
        PaymentCompleted,
        CitizenUpdated,
        CivilDefenseAttached,
    }

    public enum MaxLength
    {
        DESC = 4000,
        TEXT = 256,
        DOC = 2000,
    }

    public enum ApplicationInboxActionType
    {
        RequestSubmitted = 47,
        RequestPicked = 48,
        ReturnedToApplicant = 49,
        RequestReturnedToApplicant = 50,
        RequestRejected = 51,
        RequestCanceled = 52,
        PayFees = 53,
        RequestResubmitted = 54,
        RequestAssignedToEmployee = 55,
        RequestApproved = 56,
        RequestApprovedAndPendingForInvoicePayment = 57,
        RequestReturnedForModification = 80,
        RequestReturnedAfterModification = 81,
        RequestBasicApprovedViaEmployeeOrLicenseManager = 88,
        RequestCivilDefenseAttached = 90,
        RequestAwaitingForReAttachCivilDefense = 92,
    }

    public enum ApplicationInboxEventType
    {
        ApplicationInboxRequestReSubmittedEvent = 58,
        CancellationRequestApprovedEvent = 59,
        WorkshopModificationRequestApprovedEvent = 60,
        InformativeModificationRequestApprovedEvent = 61,
        ApplicantionInboxRequestApprovedEvent = 62,
        ApplicantionInboxRequestRejectedEvent = 63,
        ApplicationInboxRequestFeesPaidEvent = 64,
        ApplicationInboxRequestApprovedEvent = 65,
        ApplicationInboxRequestSubmittedEvent = 66,
        ApplicationInboxRequestPickedEvent = 67,
        ApplicationInboxRequestAssignedToEmployeeEvent = 68,
        ApplicationInboxRequestPendingForInvoicePaymentEvent = 69,
        CommercialModificationRequestApprovedEvent = 70,
        GatheringModificationRequestApprovedEvent = 74,
        InternshipModificationRequestApprovedEvent = 75,
        LectureModificationRequestApprovedEvent = 76,
        ConsumptiveModificationRequestApprovedEvent = 77,
        ApplicantionInboxRequestReturnedForModificationEvent = 78,
        ApplicantionInboxRequestReturnedAfterModificationEvent = 79,
        ConferenceModificationRequestApprovedEvent = 82,
        AccompanyingCommercialModificationRequestApprovedEvent = 83,
        AccompanyingConsumptiveModificationRequestApprovedEvent = 84,
        SeminarModificationRequestApprovedEvent = 85,
        ForumModificationRequestApprovedEvent = 86,
        ApplicationInboxRequestApprovedBasiclyEvent = 87,
        ApplicationInboxRequestCivilDefenseAttachedEvent = 91,
        ApplicationInboxRequestAwaitingForReAttachCivilDefenseEvent = 93,
    }

    public enum EntityTypesEnum
    {
        Speaker = 10,
        GovernmentalOrganization = 11,
        CapabilitiesHeadquarter = 4,
        ExhibitionAndConferenceCenter = 5,
        OrganizingEntitiesAndCompanies = 1,
        Company = 2,
        Hotels = 7,
        ProfessionalScientificHealthAssociation = 12,
        CharitableOrganization = 13,
        TrainingCenter = 14,
    }

    public enum NafathAction
    {
        SpRequest,
        CheckSpRequest,
    }

    public enum IntegrationHttpClient
    {
        Nafath,
        SaudiMinistryTourism,
        SMS,
    }

    public enum TemplateLanguage
    {
        Ar = 1,
        En = 2,
    }

    public static class ApplicationRoleNames
    {
        public const string Applicant = "Applicant";
        public const string GenManLic = "GenManLic";
        public const string EmpLic = "EmpLic";
    }

    public enum LocationCategory
    {
        Hotels = 37,
        CentersExhibitionsAndConferences = 38,
        EventHalls = 39,
        CommercialCenters = 40,
        IndependentMeetingRooms = 41,
        Tent = 42,
        OpenPlace = 43,
    }

    public enum LocationType
    {
        PermanentSite = 9,
        TemporarySite = 10,
        CommercialTemporarySite = 15,
    }

    public enum CommercialStatus
    {
        Active = 1,
    }

    public enum ProfileLanguage
    {
        Arabic = 95,
        English = 96,
    }

    public enum LicenseStatus
    {
        Verified = 1,
        NotValid = 2,
        NotAuthenticated = 3,
    }

    public enum EventReportStatus
    {
        WaitingForCompletion = 1, // بانتظار الاستيفاء
        BlockedForNonCompletion = 2, // حظر لعدم الاستيفاء
    }

    public enum LookupType
    {
        EducationLevel = 8, // المستوى التعليمي
        Nationality = 9 // الجنسية
    }

    public enum CalenderDocType
    {
        Poster = 1,
        Images = 2,
        Video = 3
    }
}
