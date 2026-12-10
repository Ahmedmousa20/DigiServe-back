namespace Core.Models.Notification;

public class SMSResponse
{
    public bool status { get; set; } = false;
    public string responseData { get; set; }
    public string message { get; set; }
}
