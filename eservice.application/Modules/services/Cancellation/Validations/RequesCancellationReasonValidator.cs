using core.Extensions;
using core.Models.Services.Cancellation.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Cancellation.Validations;

public class RequestCancellationReasonValidator : AbstractValidator<CancellationGeneralDataModel>
{
    public RequestCancellationReasonValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CancellationReason)
            .NotEmpty()
            .WithMessage(ErrorMessages.CANCELLATIONREASON_ISREQUERED)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.DESCRIPTION_CANNOT_EXCEED_250_CHARACTERS)
            .When(x => x.CancellationReason.HasValue());

        RuleFor(x => x.AttachmentUrl)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.ATTACHEMENT_URL_CANNOT_EXCEED_250_CHARACTERS)
            .When(x => x.CancellationReason.HasValue());
    }
}
