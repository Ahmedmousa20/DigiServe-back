using core.Models.Payments;
using FluentValidation;
using Services.Error;

namespace services.Validation.Payments;
public class InvoiceValidator : AbstractValidator<InvoiceModel>
{
    public InvoiceValidator()
    {
        RuleFor(x => x.FKRequestId)
            .NotEmpty().WithMessage(ErrorMessages.FKRequestId_RQUIERD);

        RuleFor(x => x.InvoiceNumber)
            .NotEmpty().WithMessage(ErrorMessages.InvoiceNumber);

        RuleFor(x => x.Amount)
            .NotEmpty().WithMessage(ErrorMessages.InvoiceAmount);

    }
}
