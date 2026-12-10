using FluentValidation;
using infra.Repository.Modules.Orders;
using Services.Error;

namespace services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;

public sealed class GetActiveLinkedAccountValidator : AbstractValidator<GetActiveLinkedAccountQuery>
{
    public GetActiveLinkedAccountValidator(ILinkedAccountRepository linkedAccountRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) => await linkedAccountRepository.IsLinkedAccountActiveAsync(req.LinkedAccountId, ct)
            )
            .WithMessage(ErrorMessages.LINKED_ACCOUNT_NOT_EXIST);
    }
}
