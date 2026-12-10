using FluentValidation;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.UserContext;
using Services.Error;

namespace services.Modules.Payments.Invoices.Commands.PayForLinkedAccount;

public sealed class PayForLinkedAccountValidator : AbstractValidator<PayForLinkedAccountCommand>
{
    public PayForLinkedAccountValidator(
        IInvoiceRepository invoiceRepository,
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        //RuleFor(x => x)
        //    .MustAsync(
        //        async (req, ct) =>
        //        {
        //            return await linkedAccountRepository.AnyAsync(x =>
        //                x.re == req.Model.RequestId /*&& x.CreationUserId == userContext.ProfileId.Value*/
        //            );
        //        }
        //    )
        //    .WithMessage(ErrorMessages.CAN_NOT_PAY_FOR_NOT_OWNED_REQUEST);

        RuleFor(x => x)
            .MustAsync(
                (req, ct) =>
                {
                    return invoiceRepository.AnyAsync(x => x.InvoiceNumber == req.Model.RequestId && !x.IsPaid);
                }
            )
            .WithMessage(ErrorMessages.INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE);
    }
}
