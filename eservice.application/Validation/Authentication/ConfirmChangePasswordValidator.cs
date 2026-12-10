using core.Extensions;
using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.Authentication.Commands.ConfirmChangePassword;
using static core.Enum.Enum;

namespace services.Validation.Authentication;

public sealed class ConfirmChangePasswordValidator : AbstractValidator<ConfirmChangePasswordCommand>
{
    public ConfirmChangePasswordValidator(IUserRepository userRepository)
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
            .Must(req => req.Model.Phone.IsValidPhone())
            .WithMessage(ErrorMessages.PHONE_NOT_VALID)
            .When(x => x.Model.OtpType == OTP_TYPE.PHONE);

        RuleFor(x => x.Model.NewPasword)
            .NotNull()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .Must(password => password.IsValidPassword())
            .WithMessage(ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION);

        RuleFor(x => x.Model.ConfirmedNewPassword)
            .NotNull()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .Must(password => password.IsValidPassword())
            .WithMessage(ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION)
            .Equal(x => x.Model.NewPasword)
            .WithMessage(ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(
                        x =>
                            x.Email.ToLower() == req.Model.Email.ToLower()
                            && x.Security.Otp == req.Model.Otp,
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
                    var user =
                        req.Model.OtpType == OTP_TYPE.EMAIL
                            ? await userRepository.GetByEmailForSendOtpAsync(req.Model.Email, ct)
                            : await userRepository.GetByPhoneForSendOtpAsync(req.Model.Phone, ct);

                    if (user?.Security == null || user.Security.LastOtpDate == null)
                        return false;

                    var dif = DateTime
                        .UtcNow.Subtract((DateTime)user.Security.LastOtpDate)
                        .TotalSeconds;

                    return dif <= 300
                        && user.Security.OtpVerified.HasValue
                        && user.Security.OtpVerified.Value;
                }
            )
            .WithMessage(ErrorMessages.OTP_NOT_VERIFIED);
    }
}
