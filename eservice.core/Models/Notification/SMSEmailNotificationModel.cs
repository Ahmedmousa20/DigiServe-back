using MimeKit;

namespace Core.Models.Notification;

public class SMSEmailNotificationModel
{
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string MessageType { get; set; }
    public string SmsText { get; set; }
    public MimeEntity? EmailText { get; set; }
}
