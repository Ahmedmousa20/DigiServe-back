using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Services;
using core.Extensions;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using Infrastructure.Interfaces;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New;

public sealed class MeetingRequestCategoryAndAddressModelValidator
    : AbstractValidator<MeetingRequestCategoryAndAddressModel>
{
    public MeetingRequestCategoryAndAddressModelValidator(
        IGenericRepository<EconomicSection> economicSectionRepository,
        IGenericRepository<ClassificationGroup> classificationGroupRepository,
        IGenericRepository<Category> categoryRepository,
        IGenericRepository<LookUp> lookupRepository,
        IServiceRepository serviceRepository,
        IGenericRepository<LevelOfMediaCoverage> levelOfMmediaCoverageRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FKEconomicSectionId).NotEqual(0).WithMessage(ErrorMessages.ECONOMIC_SECTION_ID_IS_RQUIRED);

        RuleFor(x => x.FKGroupId).NotEqual(0).WithMessage(ErrorMessages.GROUP_ID_IS_REQUIRED);

        RuleFor(x => x.FKCategoryId).NotEqual(0).WithMessage(ErrorMessages.CATEGORY_ID_IS_REQUIRED);

        // Optional numeric field
        RuleFor(x => x.FKActiveParticipantId)
            .GreaterThan(0)
            .When(x => x.FKActiveParticipantId.HasValue)
            .WithMessage(ErrorMessages.ACTIVE_PARTICIPANT_ID_IS_REQUIRED);

        // Required string fields
        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage(ErrorMessages.DESCRIPTION_IS_REQUIRED)
            .MaximumLength(2000)
            .WithMessage(ErrorMessages.DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS);

        // Optional string (validate if provided)
        RuleFor(x => x.ActiveParticipantName)
            .MaximumLength(250)
            .When(x => x.ActiveParticipantName.HasValue())
            .WithMessage(ErrorMessages.ACTIVE_PARTICIPANT_NAME_CANNOT_VIOLATE_250_LENGTH);

        // Required attendee counts
        RuleFor(x => x.LocalAttendeesNumber)
            .GreaterThan(0)
            .WithMessage(ErrorMessages.LOCAL_ATTENDEES_NUMBER_IS_REQUIRED);

        RuleFor(x => x.InternationalAttendeesNumber)
            .GreaterThanOrEqualTo(0)
            .WithMessage(ErrorMessages.INTERNATIONAL_ATTENDEES_NUMBER_IS_REQUIRED);

        // Required dates
        RuleFor(x => x.IssueDateGregorian).NotEmpty().WithMessage(ErrorMessages.ISSUE_DATE_GREGORIAN);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) => await economicSectionRepository.AnyAsync(x => x.Id == req.FKEconomicSectionId, ct)
            )
            .WithMessage(ErrorMessages.ECONOMIC_SECTION_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(async (req, ct) => await categoryRepository.AnyAsync(x => x.Id == req.FKCategoryId, ct))
            .WithMessage(ErrorMessages.CATEGORY_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(async (req, ct) => await classificationGroupRepository.AnyAsync(x => x.Id == req.FKGroupId, ct))
            .WithMessage(ErrorMessages.GROUP_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) => await lookupRepository.AnyAsync(x => x.Id == req.FKActiveParticipantId.Value, ct)
            )
            .WithMessage(ErrorMessages.ACTIVE_PARTICIPANT_ID_NOT_EXIST)
            .When(x => x.FKActiveParticipantId.HasValue);

        RuleForEach(x => x.MeetingMediaCoverageLevels)
            .MustAsync(async (id, ct) => await lookupRepository.AnyAsync(x => x.Id == id.FkMediaCoverageLevel, ct))
            .WithMessage(ErrorMessages.LEVEL_OF_MEDIA_COVERAGE_ID_NOT_EXIST)
            .When(x => x.MeetingMediaCoverageLevels != null && x.MeetingMediaCoverageLevels.Any());
    }
}
