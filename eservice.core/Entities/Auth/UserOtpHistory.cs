using Core.Models.Auth;

public class UserOtpHistory
{
    public int OtpId { get; set; }
    public string UserId { get; set; }

    public string Otp { get; set; }
    public DateTime RequestedAt { get; set; }
    public bool Used { get; set; }

    public ApplicationUser User { get; set; }
}
