using Core.Models.Auth;

public class UserLoginHistory
{
    public int LoginHistoryId { get; set; }
    public string UserId { get; set; }

    public DateTime LoginDate { get; set; }
    public DateTime? LogoutDate { get; set; }
    public string IPAddress { get; set; }
    public bool Success { get; set; }

    public ApplicationUser User { get; set; }
}
