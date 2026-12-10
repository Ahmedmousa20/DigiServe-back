using core.Extensions;
using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using Microsoft.Extensions.Options;
using services.Common.Commands.GenerateOtp;
using services.Configurations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Validation.Common;

public class GenerateOtpValidator : AbstractValidator<GenerateOtpCommand>
{
    public GenerateOtpValidator(IUserRepository userRepository, IOptions<OTPConfiguration> otpConfigurationOptions)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.OtpSendRequest.Email)
            .NotEmpty()
            .WithMessage(ErrorMessages.EMAIL_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.EMAIL_IS_REQUIRED)
            .When(x => x.OtpSendRequest.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .Must(req => req.OtpSendRequest.Email.IsValidEmail())
            .WithMessage(ErrorMessages.EMAIL_NOT_VALID)
            .When(x => x.OtpSendRequest.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x.OtpSendRequest.Phone)
            .NotEmpty()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .When(x => x.OtpSendRequest.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .Must(req => req.OtpSendRequest.Phone.IsValidPhone())
            .WithMessage(ErrorMessages.PHONE_NOT_VALID)
            .When(x => x.OtpSendRequest.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(x => x.Email.ToLower() == req.OtpSendRequest.Email.ToLower());
                }
            )
            .WithMessage(ErrorMessages.EMAIL_NOT_EXIST)
            .When(x => x.OtpSendRequest.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(x => x.PhoneNumber == req.OtpSendRequest.Phone);
                }
            )
            .WithMessage(ErrorMessages.PHONE_NOT_EXIST)
            .When(x => x.OtpSendRequest.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user =
                        req.OtpSendRequest.OtpType == OTP_TYPE.EMAIL
                            ? await userRepository.GetByEmailForSendOtpAsync(req.OtpSendRequest.Email, ct)
                            : await userRepository.GetByPhoneForSendOtpAsync(req.OtpSendRequest.Phone, ct);

                    if (user?.Security?.LastOtpDate == null)
                        return true;

                    var dif = DateTime.UtcNow.Subtract((DateTime)user.Security.LastOtpDate).TotalSeconds;

                    return dif > otpConfigurationOptions.Value.ExpirationInSeconds;
                }
            )
            .WithMessage(ErrorMessages.MUST_WAIT_FIRST_INTERVAL_TO_SEND_ANOTHER_OTP);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user =
                        req.OtpSendRequest.OtpType == OTP_TYPE.EMAIL
                            ? await userRepository.GetByEmailForSendOtpAsync(req.OtpSendRequest.Email, ct)
                            : await userRepository.GetByPhoneForSendOtpAsync(req.OtpSendRequest.Phone, ct);

                    if (user?.Security?.LastOtpDate == null)
                        return true;

                    var lastOtpDate = user.Security.LastOtpDate.Value;
                    var now = DateTime.UtcNow;
                    var nextAllowedSendAt = lastOtpDate.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds);

                    return now >= nextAllowedSendAt;
                }
            )
            .WithMessage(ErrorMessages.MUST_WAIT_FIRST_INTERVAL_TO_SEND_ANOTHER_OTP);
    }
}
