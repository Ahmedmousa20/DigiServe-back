using Core.Models.Auth;
using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using Microsoft.AspNetCore.Identity;
using services.Modules.Authentication.Commands.Login;
using Services.Error;
using static core.Enum.Enum;

namespace services.Validation.Authentication;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator(
        IUserRepository userRepository,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IUserProfileRepository userProfileRepository,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.UserName)
            .NotNull()
            .WithMessage(ErrorMessages.UserNameOrPasswordInvalid)
            .NotEmpty()
            .WithName(ErrorMessages.UserNameOrPasswordInvalid);

        RuleFor(x => x.Model.Password)
            .NotNull()
            .WithMessage(ErrorMessages.UserNameOrPasswordInvalid)
            .NotEmpty()
            .WithName(ErrorMessages.UserNameOrPasswordInvalid);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(x =>
                        x.UserName == req.Model.UserName && x.AuthenticationProvider == AuthenticationProvider.External
                    );
                }
            )
            .WithMessage(ErrorMessages.UserNameOrPasswordInvalid);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(x => x.UserName == req.Model.UserName && x.IsActive);
                }
            )
            .WithMessage(ErrorMessages.UserNotActive);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user = await userRepository.GetByUsernameAsync(req.Model.UserName, ct);
                    return await userProfileRepository.AnyAsync(x => x.FkUserId == user.Id && x.IsActive.Value);
                }
            )
            .WithMessage(ErrorMessages.UserNotActive);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var user = await userRepository.GetByUsernameAsync(req.Model.UserName, ct);
                    var passwordVerificationResult = passwordHasher.VerifyHashedPassword(
                        user,
                        user.PasswordHash,
                        req.Model.Password
                    );
                    return passwordVerificationResult == PasswordVerificationResult.Success
                        || passwordVerificationResult == PasswordVerificationResult.SuccessRehashNeeded;
                }
            )
            .WithMessage(ErrorMessages.UserNameOrPasswordInvalid);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await linkedAccountRepository.AnyAsync(x => x.Id == req.Model.LinkedAccountId.Value);
                }
            )
            .WithMessage(ErrorMessages.LINKED_ACCOUNT_NOT_EXIST)
            .When(x => x.Model.LinkedAccountId.HasValue);
    }
}
