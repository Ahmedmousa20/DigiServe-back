using core.Extensions;
using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using services.Common.Commands.VerifyOtp;
using services.Configurations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Validation.Common;

public sealed class VerifyOtpValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpValidator(IUserRepository userRepository, IOptions<OTPConfiguration> otpConfigurationOptions)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.Email)
            .NotEmpty()
            .WithMessage(ErrorMessages.EMAIL_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.EMAIL_IS_REQUIRED)
            .When(x => x.Model.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .Must(req => req.Model.Email.IsValidEmail())
            .WithMessage(ErrorMessages.EMAIL_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .Must(req => req.Model.Phone.IsValidPhone())
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .NotEmpty()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(
                        x => x.Email.ToLower() == req.Model.Email.ToLower() && x.Security.Otp == req.Model.Otp,
                        x => x.Include(x => x.Security)
                    );
                }
            )
            .WithMessage(ErrorMessages.OTP_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(
                        x => x.PhoneNumber == req.Model.Phone && x.Security.Otp == req.Model.Otp,
                        x => x.Include(x => x.Security)
                    );
                }
            )
            .WithMessage(ErrorMessages.OTP_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user = await userRepository.GetByEmailForSendOtpAsync(req.Model.Email, ct);

                    if (user?.Security?.LastOtpDate == null)
                        return false;

                    var otpCreatedAt = user.Security.LastOtpDate.Value;
                    var expiresAt = otpCreatedAt.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds);

                    return DateTime.UtcNow <= expiresAt;
                }
            )
            .WithMessage(ErrorMessages.OTP_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user = await userRepository.GetByPhoneForSendOtpAsync(req.Model.Phone, ct);

                    if (user?.Security?.LastOtpDate == null)
                        return false;

                    var otpCreatedAt = user.Security.LastOtpDate.Value;
                    var expiresAt = otpCreatedAt.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds);

                    return DateTime.UtcNow <= expiresAt;
                }
            )
            .WithMessage(ErrorMessages.OTP_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);
    }
}
