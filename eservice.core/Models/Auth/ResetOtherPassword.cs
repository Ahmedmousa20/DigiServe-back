namespace core.Models.Auth;

public class ResetOtherPassword
{
    public string Email { get; set; }
    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }
}
