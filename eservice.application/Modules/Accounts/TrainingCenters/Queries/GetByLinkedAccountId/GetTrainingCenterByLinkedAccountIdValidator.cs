using FluentValidation;
using infra.Repository.Modules.Accounts.TrainingCenters;
using Services.Error;

namespace services.Modules.Accounts.TrainingCenters.Queries.GetByLinkedAccountId;

internal class GetTrainingCenterByLinkedAccountIdValidator : AbstractValidator<GetTrainingCenterByLinkedAccountIdQuery>
{
    public GetTrainingCenterByLinkedAccountIdValidator(ITrainingCenterRepository trainingCenterRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await trainingCenterRepository.AnyAsync(x => x.FkLinkedAccountId == req.LinkedAccountId, ct);
                }
            )
            .WithMessage(ErrorMessages.LINKED_ACCOUNT_NOT_EXIST);
    }
}
