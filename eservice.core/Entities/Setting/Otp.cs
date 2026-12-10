using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using static core.Enum.Enum;

namespace core.Entities.Setting;

[Table(nameof(Otp), Schema = "Setting")]
public class Otp : TransactionEntityBase
{
    public string Code { get; set; }
    public bool Used { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime ExpirationDate { get; set; }
    public OTP_TYPE OtpType { get; set; }
    public MESSAGE_TYPE MessageType { get; set; }
}
