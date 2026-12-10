using FluentValidation;
using infra.Repository.Modules.Orders;
using Services.Error;

namespace services.Modules.Payments.Invoices.Commands.CreateForLinkedAccount;

public sealed class CreateInvoiceForLinkedAccountValidator : AbstractValidator<CreateInvoiceForLinkedAccountCommand>
{
    public CreateInvoiceForLinkedAccountValidator(ILinkedAccountRepository linkedAccountRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                (req, ct) =>
                {
                    return linkedAccountRepository.AnyAsync(x => x.Id == req.LinkedAccountId, ct);
                }
            )
            .WithMessage(ErrorMessages.LINKED_ACCOUNT_NOT_EXIST);
    }
}
