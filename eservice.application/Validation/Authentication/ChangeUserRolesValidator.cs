using Core.Models.Auth;
using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using infra.UserContext;
using Microsoft.AspNetCore.Identity;
using Services.Error;
using services.Modules.Authentication.Commands.ChangeUserRoles;

namespace services.Validation.Authentication;

public class ChangeUserRolesValidator : AbstractValidator<ChangeUserRolesCommand>
{
    public ChangeUserRolesValidator(
        IUserRepository userRepository,
        IUserContext userContext,
        IPasswordHasher<ApplicationUser> passwordHasher
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        // Either identifier will do; FkUserId is the reliable one.
        RuleFor(x => x.Model.Email)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => string.IsNullOrWhiteSpace(x.Model.FkUserId));

        RuleFor(x => x.Model.RolesToUser)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput);
    }
}
