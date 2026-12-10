using static core.Enum.Enum;

namespace core.Models.Auth;

public class VerifyPublicOtpModel
{
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Otp { get; set; } = null!;
    public OTP_TYPE OtpType { get; set; }
    public MESSAGE_TYPE MessageType { get; set; }
}
