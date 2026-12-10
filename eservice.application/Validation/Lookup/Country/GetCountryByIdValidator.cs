using FluentValidation;
using Infrastructure.Interfaces;
using services.Modules.Lookup.Country.Queries;
using CountryEntity = Core.Entities.Admin.Lookup.Country;

namespace services.Validation.Lookup.Country;

public sealed class GetCountryByIdValidator : AbstractValidator<GetCountryByIdIncludedRegionQuery>
{
    readonly IGenericRepository<CountryEntity> _countryRepository;

    public GetCountryByIdValidator(IGenericRepository<CountryEntity> countryRepository)
    {
        _countryRepository = countryRepository;
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await countryRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            );
    }
}
