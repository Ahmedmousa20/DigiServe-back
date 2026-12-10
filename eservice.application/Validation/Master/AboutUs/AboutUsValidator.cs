using Core.Models.Admin.Master;
using FluentValidation;
using Services.Error;
using Services.Generic.CQRS;
using AboutUsEntity = core.Entities.Master.AboutUs;

namespace Services.Validation.Master.AboutUs
{
    public class AboutUsValidator
        : AbstractValidator<CreateEntityCommand<AboutUsEntity, AboutUsModel>>
    {
        public AboutUsValidator()
        {
            RuleFor(x => x.Model.Address)
                .NotEmpty()
                .WithMessage(ErrorMessages.ADDRESS_IS_REQUIRED)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage(ErrorMessages.ADDRESS_IS_REQUIRED)
                .MaximumLength(250)
                .WithMessage(ErrorMessages.ADDRESS_CANNOT_EXCEED_250_CHARACTERS);

            RuleFor(x => x.Model.AddressAr)
                .NotEmpty()
                .WithMessage(ErrorMessages.ARABIC_ADDRESS_IS_REQUIRED)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage(ErrorMessages.ARABIC_ADDRESS_IS_REQUIRED)
                .MaximumLength(250)
                .WithMessage(ErrorMessages.ARABIC_ADDRESS_CANNOT_EXCEED_250_CHARACTERS);

            RuleFor(x => x.Model.Descreption)
                .NotEmpty()
                .WithMessage(ErrorMessages.DESCRIPTION_IS_REQUIRED)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage(ErrorMessages.DESCRIPTION_IS_REQUIRED)
                .MaximumLength(4000)
                .WithMessage(ErrorMessages.DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS);

            RuleFor(x => x.Model.DescreptionAr)
                .NotEmpty()
                .WithMessage(ErrorMessages.ARABIC_DESCRIPTION_IS_REQUIRED)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage(ErrorMessages.ARABIC_DESCRIPTION_IS_REQUIRED)
                .MaximumLength(4000)
                .WithMessage(ErrorMessages.ARABIC_DESCRIPTION_CANNOT_EXCEED_4000_CHARACTERS);
        }
    }
}
