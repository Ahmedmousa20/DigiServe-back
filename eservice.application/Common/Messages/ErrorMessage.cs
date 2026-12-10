namespace eservice.application.Common.Messages;

public static class ErrorMessage
{
    public static string Error_UserNameOrPassword_Message = "UserName or password is incorrect";
    public static int Error_UserNameOrPassword_Code = 701;

    //public static string Error_Passwordincorrect_Message = "password is incorrect";
    //public static int Error_Passwordincorrect_Code = 702;

    public static string Error_UserNameisAlready_Message = "UserName is already registered!";
    public static int Error_UserNameisAlready_Code = 703;

    public static string Error_UserNotActive_Message = "user is not active";
    public static int Error_UserNotActive_Code = 704;

    public static string Error_WrongOtp_Message = "Wrong OTP";
    public static int Error_WrongOtp_Code = 705;

    public static string Error_OtpExpired_Message = "OTP session expired";
    public static int Error_OtpExpired_Code = 706;

    public static string Error_HasDraftEvent_Message = "this user already has draft Event";
    public static int Error_HasDraftEvent_Code = 707;

    public static string Error_EventUpdatedBefore_Message =
        "this Event has updates at the same time";
    public static int Error_EventUpdatedBefore_Code = 708;

    public static string Error_FailedUserName_Message = "Failed To Send UserName";
    public static int Error_FailedUserName_Code = 711;

    public static string Error_DuplicatedNotification_Message = "Notification Key Is Duplicated";
    public static int Error_DuplicatedNotification__Code = 713;

    public static int Error_ForgetPasswordNotFound_Code = 714;
    public static int Error_ForgetPasswordTimeLimit_Code = 715;
}
