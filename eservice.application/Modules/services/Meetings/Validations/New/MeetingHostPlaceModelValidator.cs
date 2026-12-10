using core.Entities.Lookup;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Lookup.Look_Up;
using Infrastructure.Interfaces;
using Services.Error;
using services.Modules.Accounts.Halls.Queries.GetById;

namespace services.Modules.services.Meetings.Validations.New;

public sealed class MeetingHostPlaceModelValidator : AbstractValidator<MeetingHostPlaceModel>
{
    public MeetingHostPlaceModelValidator(
        IHallRepository hallRepository,
        ILookupRepository lookupRepository,
        IGenericRepository<SubLookup> subLookupRepository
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

        //RuleFor(x => x.HallIds)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.HALL_IDS_IS_REQUIRED)
        //    .Must(x => x.Any())
        //    .WithMessage(ErrorMessages.HALL_IDS_IS_REQUIRED);

        RuleForEach(x => x.HallIds.Select(x => new GetHallByIdQuery(x.FkHallId)))
            .SetValidator(new GetHallByIdValidator(hallRepository))
            .When(x => x.HallIds != null && x.HallIds.Any());

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await subLookupRepository.AnyAsync(x => x.Id == req.FKCityId);
                }
            )
            .WithMessage(ErrorMessages.CITY_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(x => x.Id == req.FKRegionId);
                }
            )
            .WithMessage(ErrorMessages.REGION_ID_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(x => x.Id == req.FKLocationCategoryId);
                }
            )
            .WithMessage(ErrorMessages.LOCATION_ID_CATEGORY_NOT_EXIST);
    }
}
