using FluentValidation;
using infra.Repository.Modules.Accounts.Speakers;
using infra.UserContext;
using Services.Error;

namespace services.Modules.Accounts.Speakers.Commands.Register;

public sealed class RegisterSpeakerValidator : AbstractValidator<RegisterSpeakerCommand>
{
    public RegisterSpeakerValidator(ISpeakerRepository speakerRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await speakerRepository.AnyAsync(x => x.CreationUserId == userContext.ProfileId.Value);
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
    }
}
