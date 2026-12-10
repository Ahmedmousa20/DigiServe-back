using Core.Models.Login;

namespace Core.Responses.Admin.Login;

public class UserProfileResponse
{
    public string? Message { get; set; }
    public bool Succeeded { get; set; }
    public UserProfileModel Profile { get; set; }
    public int? MessageCode { get; set; }
    public bool EmailSent { get; set; } = false;
    public bool SMSSent { get; set; } = false;
}
