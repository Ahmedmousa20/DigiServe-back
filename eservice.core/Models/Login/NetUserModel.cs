namespace Core.Models.Login;

public class AddNetUserModel
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsActive { get; set; } = true;
}
