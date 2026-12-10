using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Services.Error;
using services.Modules.Authentication.Commands.AddUserProfile;

namespace services.Validation.Authentication;

public sealed class AddUserProfileValidator : AbstractValidator<AddUserProfileCommand>
{
    public AddUserProfileValidator(
        IUserProfileRepository userProfileRepository,
        IUserRepository userRepository,
        IUserContext userContext
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.PhoneNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED);

        RuleFor(x => x.Model.FkDepartmentId)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.FkJobId)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.RolesToUser)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.Email)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.Password)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput);

        //RuleFor(x => x).Must(req => req.Model.PhoneNumber.IsValidPhone()).WithMessage(ErrorMessages.PHONE_NOT_VALID);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await userRepository.AnyAsync(x => x.Email == req.Model.Email);
                }
            )
            .WithMessage(ErrorMessages.EmailAlreadyExists);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await userRepository.AnyAsync(x => x.PhoneNumber == req.Model.PhoneNumber);
                }
            )
            .WithMessage(ErrorMessages.PHONE_ALREADY_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await userRepository.AnyAsync(x => x.UserName == req.Model.UserName);
                }
            )
            .WithMessage(ErrorMessages.UserNameAlreadyExists);
    }
}
