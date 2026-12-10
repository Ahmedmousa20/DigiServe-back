using Core.Entities.Auth;

namespace core.Models.Auth;

public sealed class UserModel
{
    public string Id { get; set; }
    public UserProfile Profile { get; set; }
    public UserAuditing Auditing { get; set; }
    public UserSecurity Security { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreationDate { get; set; }

    public ICollection<UserLoginHistory> LoginHistories { get; set; } = new List<UserLoginHistory>();
    public ICollection<UserOtpHistory> OtpHistories { get; set; } = new List<UserOtpHistory>();
}
