using FluentValidation;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Commands.PayForApplicationInboxRequest;

public sealed class PayInvoiceForApplicationInboxRequestValidator
    : AbstractValidator<PayInvoiceForApplicationInboxRequestCommand>
{
    public PayInvoiceForApplicationInboxRequestValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IInvoiceRepository invoiceRepository,
        IUserContext userContext
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await applicationInboxRequestRepository.AnyAsync(x =>
                        x.RequestNumber == req.Model.RequestId /*&& x.CreationUserId == userContext.ProfileId.Value*/
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_PAY_FOR_NOT_OWNED_REQUEST);

        RuleFor(x => x)
            .MustAsync(
                (req, ct) =>
                {
                    return applicationInboxRequestRepository.AnyAsync(x =>
                        x.RequestNumber == req.Model.RequestId
                        //&& x.CreationUserId == userContext.ProfileId.Value
                        && x.FKStatusId == (int)ApplicationRequestStatus.PendingInvoicePayment
                    );
                }
            )
            .WithMessage(ErrorMessages.INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE);

        RuleFor(x => x)
            .MustAsync(
                (req, ct) =>
                {
                    return invoiceRepository.AnyAsync(x => x.FKRequestId == req.Model.RequestId && !x.IsPaid);
                }
            )
            .WithMessage(ErrorMessages.INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE);
    }
}
