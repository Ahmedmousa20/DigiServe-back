using static core.Enum.Enum;

namespace core.Models.Auth;

public sealed class SendPublicOtpModel
{
    public string Email { get; set; }
    public string Phone { get; set; }
    public OTP_TYPE OtpType { get; set; }
    public MESSAGE_TYPE MessageType { get; set; }
}
