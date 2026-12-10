namespace Core.Models.Auth.Login;

public class LoginModel
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public int? LinkedAccountId { get; set; }
}
