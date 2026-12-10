using core.Extensions;
using Core.Models.Auth;
using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using infra.UserContext;
using Microsoft.AspNetCore.Identity;
using Services.Error;
using services.Modules.Admin.Login.Commands.ChangePassword;

namespace services.Validation.Authentication;

public sealed class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator(
        IUserRepository userRepository,
        IUserContext userContext,
        IPasswordHasher<ApplicationUser> passwordHasher
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.OldPassword)
            .NotNull()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .Must(password => password.IsValidPassword())
            .WithMessage(ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION);

        RuleFor(x => x.Model.NewPassword)
            .NotNull()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .Must(password => password.IsValidPassword())
            .WithMessage(ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION);

        RuleFor(x => x.Model.ConfirmPassword)
            .NotNull()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.PASSSWORD_IS_REQUIRED)
            .Must(password => password.IsValidPassword())
            .WithMessage(ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user = await userRepository.GetByIdAsyncForStringKeys(userContext.UserId.Value);

                    var passwordVerificationResult = passwordHasher.VerifyHashedPassword(
                        user,
                        user.PasswordHash,
                        req.Model.OldPassword
                    );
                    return passwordVerificationResult == PasswordVerificationResult.SuccessRehashNeeded
                        || passwordVerificationResult == PasswordVerificationResult.Success;
                }
            )
            .WithMessage(ErrorMessages.PASSSWORD_NOT_CORRECT);
    }
}
