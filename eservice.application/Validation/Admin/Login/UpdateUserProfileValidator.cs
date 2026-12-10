using core.Extensions;
using FluentValidation;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Services.Error;
using services.Modules.Admin.Login.Commands.Update;

namespace services.Validation.Admin.Login;

/// <summary>
///  needed to write validation
/// </summary>
public sealed class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileValidator(IUserProfileRepository userRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        // write validation

        RuleFor(x => x).Must(req => req.Model.PhoneNumber.IsValidPhone()).WithMessage(ErrorMessages.PHONE_NOT_VALID);
        RuleFor(x => x.Model.PhoneNumber)
            .MustAsync(
                async (phone, ctx) =>
                {
                    var userId = userContext.UserId.Value;

                    var exists = await userRepository.AnyAsync(u => u.PhoneNumber == phone && u.FkUserId != userId);

                    return !exists;
                }
            )
            .When(x => !string.IsNullOrWhiteSpace(x.Model.PhoneNumber))
            .WithMessage(ErrorMessages.PHONE_NOT_EXIST);

        RuleFor(x => x.Model.FullNameAr)
            .MustAsync(
                async (name, ctx) =>
                {
                    var current = userContext.UserId.Value;
                    return !await userRepository.AnyAsync(x => x.FullNameAr == name && x.FkUserId != current);
                }
            )
            .When(x => x.Model.FullNameAr != null)
            .WithMessage(ErrorMessages.Name_NOT_EXIST);

        RuleFor(x => x.Model.Email)
            .MustAsync(
                async (email, ctx) =>
                {
                    var current = userContext.UserId.Value;
                    return !await userRepository.AnyAsync(x => x.Email == email && x.FkUserId != current);
                }
            )
            .When(x => x.Model.Email != null)
            .WithMessage(ErrorMessages.EmailAlreadyExists);
    }
}
