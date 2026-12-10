using Core.Entities.Auth;
using Core.Models;

namespace core.Models.Auth;

public class applicationUserModel : TransactionEntityBaseModel
{
    public UserProfile Profile { get; set; }
    public UserAuditing Auditing { get; set; }
    public UserSecurity Security { get; set; }
    public bool IsActive { get; set; }

    // Navigation collections
    public ICollection<UserLoginHistory> LoginHistories { get; set; } = new List<UserLoginHistory>();
    public ICollection<UserOtpHistory> OtpHistories { get; set; } = new List<UserOtpHistory>();
}
