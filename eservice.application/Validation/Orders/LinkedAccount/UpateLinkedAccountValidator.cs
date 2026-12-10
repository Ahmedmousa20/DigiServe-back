using FluentValidation;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Services.Error;
using services.Modules.Accounts.LinkedAccount.Commands.Update;

namespace services.Validation.Orders.LinkedAccount;

public sealed class UpdateLinkedAccountValidator : AbstractValidator<UpdateLinkedAccountCommand>
{
    public UpdateLinkedAccountValidator(
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository,
        IStatusRepository statusRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await linkedAccountRepository.AnyAsync(x => x.Id == req.Model.LinkedAccountId, ct);
                }
            )
            .WithMessage(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await statusRepository.AnyAsync(x => x.Id == req.Model.StatusId, ct);
                }
            )
            .WithMessage(ErrorMessages.STATUS_NOT_FOUND);
    }
}
