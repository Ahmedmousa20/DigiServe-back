using FluentValidation;
using infra.Repository.Modules.Accounts.Speakers;
using Services.Error;

namespace services.Modules.Accounts.Speakers.Queries.GetByLinkedAccountId;

public sealed class GetSpeakerByLinkedAccountIdValidator : AbstractValidator<GetSpeakerByLinkedAccountIdQuery>
{
    public GetSpeakerByLinkedAccountIdValidator(ISpeakerRepository speakerRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                (req, ct) =>
                {
                    return speakerRepository.AnyAsync(x => x.FkLinkedAccountId == req.LinkedAccountId, ct);
                }
            )
            .WithMessage(ErrorMessages.SPEAKER_NOT_FOUND);
    }
}
