using core.Extensions;
using FluentValidation;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Setting.Otps;
using Microsoft.Extensions.Options;
using services.Common.Commands.SendPublicOtp;
using services.Configurations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Validation.Authentication;

public class SendPublicOtpValidator : AbstractValidator<SendPublicOtpCommand>
{
    public SendPublicOtpValidator(
        IOptions<OTPConfiguration> otpConfigurationOptions,
        IUserProfileRepository userProfileRepository,
        IOtpRepository otpRepository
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

        RuleFor(x => x.Model.Phone)
            .NotEmpty()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);
        RuleFor(x => x)
            .Must(req => req.Model.Email.IsValidEmail())
            .WithMessage(ErrorMessages.EMAIL_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .Must(req => req.Model.Phone.IsValidPhone())
            .WithMessage(ErrorMessages.PHONE_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await userProfileRepository.AnyAsync(x => x.Phone == req.Model.Phone);
                }
            )
            .WithMessage(ErrorMessages.PHONE_EXIST)
            .When(x => x.Model.MessageType == MESSAGE_TYPE.REGISTER && x.Model.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await userProfileRepository.AnyAsync(x => x.Email == req.Model.Email);
                }
            )
            .WithMessage(ErrorMessages.PHONE_EXIST)
            .When(x => x.Model.MessageType == MESSAGE_TYPE.REGISTER && x.Model.OtpType == OTP_TYPE.EMAIL);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var otp =
                        req.Model.OtpType == OTP_TYPE.EMAIL
                            ? await otpRepository.GetLastOtpOtpForCheckIntervalAsyc(
                                x => x.Email == req.Model.Email && !x.Used && x.OtpType == req.Model.OtpType,
                                ct
                            )
                            : await otpRepository.GetLastOtpOtpForCheckIntervalAsyc(
                                x => x.Phone == req.Model.Phone && !x.Used && x.OtpType == req.Model.OtpType,
                                ct
                            );

                    if (otp is null)
                        return true;

                    var lastOtpDate = otp.CreationDate;
                    var now = DateTime.UtcNow;
                    var nextAllowedSendAt = lastOtpDate.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds);

                    return now >= nextAllowedSendAt;
                }
            )
            .WithMessage(ErrorMessages.MUST_WAIT_FIRST_INTERVAL_TO_SEND_ANOTHER_OTP);
    }
}
