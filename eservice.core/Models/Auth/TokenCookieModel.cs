namespace Core.Models.Auth;

public class TokenCookieModel
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public string RefreshJti { get; set; }
}
