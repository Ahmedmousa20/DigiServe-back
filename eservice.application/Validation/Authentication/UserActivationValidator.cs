using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Services.Error;
using services.Modules.Authentication.Commands.UserActivation;

namespace services.Validation.Authentication;

internal class UserActivationValidator : AbstractValidator<UserActivationCommand>
{
    public UserActivationValidator(
        IUserProfileRepository userProfileRepository,
        IUserRepository userRepository,
        IUserContext userContext
    )
    {
        RuleFor(x => x.Model.Email)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.isActive)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(x => x.Email == req.Model.Email);
                }
            )
            .WithMessage(ErrorMessages.UserNotFound);
    }
}
