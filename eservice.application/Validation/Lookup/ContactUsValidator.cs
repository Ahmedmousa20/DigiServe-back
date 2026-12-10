using Core.Models.Admin.Master;
using FluentValidation;

namespace services.Validation.Lookup;

internal class ContactUsValidator : AbstractValidator<ContactUsModel>
{
    public ContactUsValidator()
    {
        RuleFor(x => x.FkLookupId).NotNull().WithMessage("contact_us_type_is_required");

        RuleFor(x => x.ContactReason)
            .NotEmpty()
            .WithMessage("Name_is_required")
            .MaximumLength(250)
            .WithMessage("Name_cannot_exceed_250_characters");
    }
}
