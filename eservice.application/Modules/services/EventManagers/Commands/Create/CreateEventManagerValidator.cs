using core.Entities.Lookup;
using core.Extensions;
using Core.Entities.Admin.Setting;
using FluentValidation;
using Infrastructure.Interfaces;
using Services.Error;

namespace services.Modules.services.EventManagers.Commands.Create;

public sealed class CreateEventManagerValidator : AbstractValidator<CreateEventManagerCommand>
{
    public CreateEventManagerValidator(
        IGenericRepository<LookUp> lookupRepository,
        IGenericRepository<EnumValue> enumValueRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.FullNameAr)
            .NotNull()
            .WithMessage(ErrorMessages.EVENT_MANAGER_NAME_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.EVENT_MANAGER_NAME_IS_REQUIRED)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.EVENT_MANAGER_NAME_VIOLATE_LENGTH_MAX_LENGTH_250);

        RuleFor(x => x.Model.FullNameEn)
            .NotNull()
            .WithMessage(ErrorMessages.EVENT_MANAGER_NAME_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.EVENT_MANAGER_NAME_IS_REQUIRED)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.EVENT_MANAGER_NAME_VIOLATE_LENGTH_MAX_LENGTH_250);

        RuleFor(x => x.Model.DocumentNumber)
            .NotNull()
            .WithMessage(ErrorMessages.EVENT_MANAGER_EMAIL_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.EVENT_MANAGER_EMAIL_IS_REQUIRED)
            .MaximumLength(50)
            .WithMessage(ErrorMessages.EVENT_MANAGER_EMAIL_IS_REQUIRED);

        RuleFor(x => x.Model.Email)
            .NotNull()
            .WithMessage(ErrorMessages.EVENT_MANAGER_EMAIL_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.EVENT_MANAGER_EMAIL_IS_REQUIRED)
            .Must(email => email.IsValidEmail())
            .WithMessage(ErrorMessages.EMAIL_NOT_VALID);

        RuleFor(x => x.Model.PhoneNumber)
            .NotNull()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.PHONE_IS_REQUIRED);

        RuleFor(x => x.Model.ReplacementPhoneNumber)
            .NotNull()
            .WithMessage(ErrorMessages.PHONE_NOT_VALID)
            .NotEmpty()
            .WithMessage(ErrorMessages.PHONE_NOT_VALID);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(x => x.Id == req.Model.FKDocumentTypeId);
                }
            )
            .WithMessage(ErrorMessages.EVENT_MANAGER_DOCUMENT_TYPE_NOT_EXIST);
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(x => x.Id == req.Model.FKEducationLevelId);
                }
            )
            .WithMessage(ErrorMessages.EVENT_MANAGER_EDUCATION_LEVEL_NOT_EXIST);
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await enumValueRepository.AnyAsync(x => x.Id == req.Model.FKGanderId);
                }
            )
            .WithMessage(ErrorMessages.EVENT_MANAGER_GANDER_ID_NOT_EXIST);
    }
}
