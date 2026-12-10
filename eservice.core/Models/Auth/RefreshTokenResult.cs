namespace Core.Models.Auth;

public class RefreshTokenResult
{
    public bool Success { get; set; }
    public string NewAccessToken { get; set; }
    public string ErrorMessageKey { get; set; }
    public string? ErrorMessage { get; set; }
}
