using Core.Models.Auth;
using FluentValidation;
using infra.Repository.Modules.Authentication.UserProfile;
using Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.Authentication.Commands.Login;

namespace services.Modules.Authentication.Validators;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator(
        Lazy<ApplicationDBContext> dBContext,
        UserManager<ApplicationUser> userManager,
        IUserProfileRepository userProfileRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        //NationalId required +unique
        RuleFor(x => x.Model.NationalId)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .MustAsync(
                async (nationalId, ct) =>
                {
                    var existingUser = await userManager.FindByNameAsync(nationalId);
                    if (existingUser == null)
                        return true; // No user exists → OK

                    // Ensure profile is loaded
                    var profile =
                        existingUser.Profile
                        ?? await dBContext
                            .Value.UserProfile.AsNoTracking()
                            .FirstOrDefaultAsync(p => p.FkUserId == existingUser.Id, ct);

                    // If no profile found → treat as unverified → OK
                    if (profile == null)
                        return true;

                    // ❗ Allow if at least one (email or phone) is NOT verified
                    var bothVerified = profile.IsEmailVerified && profile.IsPhoneVerified;

                    return !bothVerified;
                }
            )
            .WithMessage(ErrorMessages.UserNameAlreadyExists);

        RuleFor(x => x.Model.Email)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .MustAsync(
                async (dto, email, ct) =>
                {
                    if (string.IsNullOrWhiteSpace(email))
                        return true;

                    // Check if any user already has this email
                    var emailExists = await userManager.Users.AsNoTracking().AnyAsync(u => u.Email == email, ct);

                    return !emailExists;
                }
            )
            .WithMessage(ErrorMessages.EmailAlreadyExists);

        RuleFor(x => x.Model.PhoneNumber)
            .NotEmpty()
            .When(x =>
                !string.IsNullOrEmpty(x.Model.NationalId)
                && (x.Model.NationalId.StartsWith("1") || x.Model.NationalId.StartsWith("2"))
            )
            .WithMessage(ErrorMessages.RequiredInput)
            .MustAsync(
                async (dto, phone, ct) =>
                {
                    if (string.IsNullOrWhiteSpace(phone))
                        return true;

                    // Check if any user already has this phone
                    var phoneExists = await userManager.Users.AsNoTracking().AnyAsync(u => u.PhoneNumber == phone, ct);

                    return !phoneExists;
                }
            )
            .WithMessage(ErrorMessages.PHONE_ALREADY_EXIST);

        // Password required & min length
        RuleFor(x => x.Model.Password)
            .NotNull()
            .NotEmpty()
            .WithMessage("كلمة المرور مطلوبة")
            .MinimumLength(8)
            .WithMessage("كلمة المرور يجب ألا تقل عن 8 أحرف")
            .Matches(@"[A-Z]")
            .WithMessage("كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل")
            .Matches(@"[a-z]")
            .WithMessage("كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل")
            .Matches(@"\d")
            .WithMessage("كلمة المرور يجب أن تحتوي على رقم واحد على الأقل")
            .Matches(@"[!@#$%^&*(),.?""{}|<>]")
            .WithMessage("كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل");

        // ConfirmPassword must match
        RuleFor(x => x.Model.ConfirmPassword)
            .Equal(x => x.Model.Password)
            .WithMessage("كلمة المرور وتأكيد كلمة المرور غير متطابقين");

        // BirthDate validation (at least 18 years old)
        RuleFor(x => x.Model.BirthDate)
            .NotNull()
            .Must(birthDate => birthDate <= DateTime.Today.AddYears(-10))
            .WithMessage("يجب أن يكون عمر المستخدم 10 سنة على الأقل");

        // Gender required
        RuleFor(x => x.Model.GenderID).GreaterThan(0).WithMessage("يجب اختيار النوع");

        // City required
        RuleFor(x => x.Model.CityId).GreaterThan(0).WithMessage("يجب اختيار المدينة");

        // Region required
        RuleFor(x => x.Model.RegionId).GreaterThan(0).WithMessage("يجب اختيار المنطقة");
    }
}
