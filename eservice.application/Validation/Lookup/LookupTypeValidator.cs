using core.Models.Admin.Lookup;
using FluentValidation;

namespace services.Validation.Lookup
{
    public class LookupTypeValidator : AbstractValidator<LookupTypeModel>
    {
        public LookupTypeValidator()
        {
            RuleFor(x => x.TypeAr)
                .NotEmpty()
                .WithMessage("Arabic_Name_is_required")
                .MaximumLength(250)
                .WithMessage("Arabic_Name_cannot_exceed_250_characters");

            RuleFor(x => x.TypeEn)
                .NotEmpty()
                .WithMessage("Name_is_required")
                .MaximumLength(250)
                .WithMessage("Name_cannot_exceed_250_characters");
        }
    }
}
