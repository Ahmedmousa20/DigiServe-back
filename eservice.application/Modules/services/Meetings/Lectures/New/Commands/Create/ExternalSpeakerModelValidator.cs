using core.Models.Services.Meetings.Lectures.New.ReadModels;
using FluentValidation;
using infra.Repository.Modules.Lookup.Look_Up;

public sealed class ExternalSpeakerModelValidator : AbstractValidator<ExternalSpeakerModel>
{
    public ExternalSpeakerModelValidator(ILookupRepository lookupRepository)
    {
        RuleFor(x => x.FullNameAr)
            .NotEmpty().WithMessage("Arabic name is required.");

        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress().WithMessage("Valid email is required.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.");

        RuleFor(x => x.FkCountryId)
            .NotNull().GreaterThan(0).WithMessage("Country is required.");

        RuleFor(x => x.countryCodeNumber)
            .NotEmpty().WithMessage("Country code is required.");

        RuleFor(x => x.FkNationalityId)
            .NotNull().GreaterThan(0).WithMessage("Nationality is required.");

        RuleFor(x => x.FkDocumentTypeId)
            .NotNull().GreaterThan(0).WithMessage("Document type is required.");

        RuleFor(x => x.DocumentNumber)
            .NotEmpty().WithMessage("Document number is required.");


    }
}
