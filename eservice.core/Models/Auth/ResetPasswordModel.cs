using static core.Enum.Enum;

namespace Core.Models.Auth;

public class ResetPasswordModel
{
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string Otp { get; set; }
    public string NewPasword { get; set; }
    public string ConfirmedNewPassword { get; set; }
    public OTP_TYPE OtpType { get; set; }
}
