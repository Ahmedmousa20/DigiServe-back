using core.Entities.Setting;
using core.Extensions;
using FluentValidation;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Options;
using services.Common.Commands.VerifyPublicOtp;
using services.Configurations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Validation.Common;

public sealed class VerifyPublicOtpValidator : AbstractValidator<VerifyPublicOtpCommand>
{
    public VerifyPublicOtpValidator(
        IGenericRepository<Otp> otpRepository,
        IOptions<OTPConfiguration> otpConfigurationOptions
    )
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
                    var otp =
                        req.Model.OtpType == OTP_TYPE.EMAIL
                            ? await otpRepository.FindByConditionAsync(
                                x =>
                                    x.Email == req.Model.Email
                                    && x.Code == req.Model.Otp
                                    && !x.Used
                                    && x.OtpType == req.Model.OtpType,
                                ct
                            )
                            : await otpRepository.FindByConditionAsync(
                                x =>
                                    x.Phone == req.Model.Phone
                                    && x.Code == req.Model.Otp
                                    && !x.Used
                                    && x.OtpType == req.Model.OtpType,
                                ct
                            );

                    // No unused row matches the submitted code: it is wrong, already consumed,
                    // or superseded by a resend. Either way it must not verify.
                    if (otp is null)
                        return false;

                    var otpCreatedAt = otp.CreationDate;
                    var expiresAt = otpCreatedAt.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds);

                    return DateTime.UtcNow <= expiresAt;
                }
            )
            .WithMessage(ErrorMessages.OTP_NOT_VALID);
    }
}
