using core.Extensions;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.EventManagers;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New;

public sealed class MeetingRequestOwnerDataModelValidator : AbstractValidator<MeetingRequestOwnerDataModel>
{
    public MeetingRequestOwnerDataModelValidator(IEventManagerRepository eventManagerRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.IsGovernmentAgency).NotNull().WithMessage(ErrorMessages.IS_GOVERNMENT_AGENCY_IS_REQUIRED);

        //RuleFor(x => x.InsideTheKingdom).NotNull().WithMessage(ErrorMessages.INSIDE_THE_KINGDOM_IS_REQUIRED);

        //RuleFor(x => x.UnifiedNumber)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.UNIFIED_NUMBER_IS_REQUIRED)
        //    .MaximumLength(50)
        //    .WithMessage(ErrorMessages.UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS)
        //    .When(x => x.InsideTheKingdom.Value);

        When(
            x => !x.IsGovernmentAgency.Value,
            () =>
            {
                RuleFor(x => x.AttachmentUrl)
                    .MaximumLength(400)
                    .When(x => x.AttachmentUrl.HasValue())
                    .WithMessage(ErrorMessages.ATTACHMENT_URL_CANNOT_EXCEED_400_CHARACTERS);
            }
        );
        When(
            x => x.InsideTheKingdom.HasValue && !x.InsideTheKingdom.Value && x.IsGovernmentAgency.Value,
            () =>
            {
                RuleFor(x => x.OwnerName)
                    .NotEmpty()
                    .WithMessage(ErrorMessages.UNIFIED_NUMBER_IS_REQUIRED)
                    .MaximumLength(50)
                    .WithMessage(ErrorMessages.UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS);

                RuleFor(x => x.CommercialActivityName)
                    .NotEmpty()
                    .WithMessage(ErrorMessages.COMMERCIAL_ACTIVITY_NAME_IS_REQUIRED)
                    .MaximumLength(50)
                    .WithMessage(ErrorMessages.COMMERCIAL_ACTIVITY_NAME_VIOLATE_MAX_LENGTH_50)
                    .When(x => x.InsideTheKingdom.Value);

                RuleFor(x => x.OfficialAssigneeName)
                    .NotEmpty()
                    .WithMessage(ErrorMessages.OFFICIAL_ASSIGNEE_NAME_IS_REQUIRED)
                    .MaximumLength(50)
                    .WithMessage(ErrorMessages.OFFICIAL_ASSIGNEE_NAME_VIOLATE_MAX_LENGTH_50);

                RuleFor(x => x.Email)
                    .NotEmpty()
                    .WithMessage(ErrorMessages.EMAIL_IS_REQUIRED)
                    .MaximumLength(50)
                    .WithMessage(ErrorMessages.EMAIL_VOILATE_MAX_LENGTH_50)
                    .Must(x => x.IsValidEmail())
                    .WithMessage(ErrorMessages.EMAIL_NOT_VALID);

                RuleFor(x => x.PhoneNumber)
                    .NotEmpty()
                    .WithMessage(ErrorMessages.PHONE_IS_REQUIRED)
                    .MaximumLength(50)
                    .WithMessage(ErrorMessages.PHONE_NUMBER_VIOLATE_MAX_LENGTH_50);
                //.Must(x => x.IsValidPhone())
                //.WithMessage(ErrorMessages.PHONE_NOT_VALID);
            }
        );

        RuleFor(x => x.FKEventManagerId).GreaterThan(0).WithMessage(ErrorMessages.EVENT_MANAGER_ID_IS_REQUIRED);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await eventManagerRepository.AnyAsync(x => x.Id == req.FKEventManagerId, ct);
                }
            )
            .WithMessage(ErrorMessages.EVENT_MANAGER_ID_NOT_EXIST);
    }
}
