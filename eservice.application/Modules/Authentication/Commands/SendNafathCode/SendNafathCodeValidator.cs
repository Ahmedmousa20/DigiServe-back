using FluentValidation;
using infra.Repository.Modules.Authentication.UserProfile;
using Services.Error;

namespace services.Modules.Authentication.Commands.SendNafathCode;

public sealed class SendNafathCodeValidator : AbstractValidator<SendNafathCodeCommand>
{
    public SendNafathCodeValidator(IUserProfileRepository userProfileRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync((req, ct) => userProfileRepository.AnyAsync(x => x.NationalId == req.NationalId, ct))
            .WithMessage(ErrorMessages.NATIONAL_ID_NOT_REGISTERD);
    }
}
