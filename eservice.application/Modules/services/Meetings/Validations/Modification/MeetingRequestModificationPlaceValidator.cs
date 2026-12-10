using Core.Entities.Admin.Setting;
using core.Models.Services.Meetings.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using Infrastructure.Interfaces;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.Modification;

public class MeetingRequestModificationPlaceValidator : AbstractValidator<MeetingRequestModificationPlaceModel>
{
    public MeetingRequestModificationPlaceValidator(
        ILookupRepository lookupRepository,
        IGenericRepository<EnumValue> enumValueRepository,
        ISubLookupRepository subLookupRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FKRegionId).NotEqual(0).WithMessage(ErrorMessages.REGION_ID_IS_REQUIRED);

        RuleFor(x => x.FKCityId).NotEqual(0).WithMessage(ErrorMessages.CITY_ID_IS_REQUIRED);

        RuleFor(x => x.FKLocationCategoryId).NotEqual(0).WithMessage(ErrorMessages.LOCATION_CATEGORY_ID_IS_REQUIRED);

        RuleFor(x => x.FKLocationId).NotEqual(0).WithMessage(ErrorMessages.LOCATION_ID_IS_REQUIRED);

        RuleFor(x => x.AmountOfRentedArea).NotEqual(0).WithMessage(ErrorMessages.AMOUNT_OF_RENTED_AREA_IS_REQUIRED);

        RuleFor(x => x.NumberRegions).NotEqual(0).WithMessage(ErrorMessages.NUMBER_OF_REGIONS_IS_REQUIRED);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(l => l.Id == req.FKRegionId, ct);
                }
            )
            .WithMessage(ErrorMessages.REGION_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await enumValueRepository.AnyAsync(l => l.Id == req.FKLocationCategoryId, ct);
                }
            )
            .WithMessage(ErrorMessages.LOCATION_ID_CATEGORY_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(l => l.Id == req.FKRegionId, ct);
                }
            )
            .WithMessage(ErrorMessages.REGION_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await subLookupRepository.AnyAsync(l => l.Id == req.FKCityId, ct);
                }
            )
            .WithMessage(ErrorMessages.LOCATION_ID_CATEGORY_NOT_EXIST);
    }
}
