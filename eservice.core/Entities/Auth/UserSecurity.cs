using Core.Models.Auth;
using static core.Enum.Enum;

public class UserSecurity
{
    public int SecurityId { get; set; }
    public string UserId { get; set; }

    // Security State
    public bool IsActive { get; set; } = true;
    public DateTime? LastChangedPassword { get; set; }
    public string IPAddress { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public DateTime? LastLogoutDate { get; set; }
    public DateTime? ForgetPasswordDate { get; set; }
    public int ForgetPasswordCount { get; set; }
    public string Otp { get; set; }
    public OTP_TYPE OtpType { get; set; }
    public bool? OtpVerified { get; set; }
    public DateTime? LastOtpDate { get; set; }

    public ApplicationUser User { get; set; }
}
