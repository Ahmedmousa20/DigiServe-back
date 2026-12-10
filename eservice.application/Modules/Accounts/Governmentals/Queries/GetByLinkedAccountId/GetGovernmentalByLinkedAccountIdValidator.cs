using FluentValidation;
using infra.Repository.Modules.Accounts.Governmentals;
using Services.Error;

namespace services.Modules.Accounts.Governmentals.Queries.GetByLinkedAccountId;

public sealed class GetGovernmentalByLinkedAccountIdValidator : AbstractValidator<GetGovernmentalByLinkedAccountIdQuery>
{
    public GetGovernmentalByLinkedAccountIdValidator(IGovernmentalRepository governmentalRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                (req, ct) =>
                {
                    return governmentalRepository.AnyAsync(x => x.FkLinkedAccountId == req.LinkedAccountId, ct);
                }
            )
            .WithMessage(ErrorMessages.GOVERNMENTAL_NOT_FOUND);
    }
}
