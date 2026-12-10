using AutoMapper;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using MediatR;
using CountryEntity = Core.Entities.Admin.Lookup.Country;

namespace services.Modules.Lookup.Country.Queries;

internal sealed class GetCountryByIdIncludedRegionHandler(
    IGenericRepository<CountryEntity> repository,
    IMapper mapper
) : IRequestHandler<GetCountryByIdIncludedRegionQuery, CountryModel>
{
    public async Task<CountryModel> Handle(
        GetCountryByIdIncludedRegionQuery request,
        CancellationToken cancellationToken
    )
    {
        var country = (
            await repository.GetWithIncludesAndConditionAsync(
                c => c.Id == request.Id,
                c => c.Regions
            )
        )?.FirstOrDefault();
        return mapper.Map<CountryModel>(country);
    }
}
