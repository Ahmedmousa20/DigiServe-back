using core.Models.Auth;
using Core.Models.Auth;
using Core.Models.Auth.Login;

namespace Services.Authentication.AdminAuth;

public interface IexternalAuthService
{
    Task<AuthModel> LoginAsync(LoginModel Model);
    Task<AuthModel> ConfirmOtpAsync(ResetPasswordModel Model);
    Task<AuthModel> LoginByNafathAsync(string AuthCode);
    Task<int> ForgetPassword(string nid);
    Task GenerateOtpForChangePasswordAsync(OtpSendRequest req);
    Task<object> ConfirmChangePasswordOtpAsync(ResetPasswordModel model);
    Task SetUserLogoutTimeAsync();
}
