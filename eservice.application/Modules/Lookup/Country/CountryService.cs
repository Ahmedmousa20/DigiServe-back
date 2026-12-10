using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class CountryService
    : GenericService<Country, CountryModel, IGenericRepository<Country>, LookupFilterParams>,
        ICountryService
{
    private readonly IMapper _mapper;
    private readonly IGenericRepository<Country> _repository;

    public CountryService(IGenericRepository<Country> repository, IMapper mapper)
        : base(repository, mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CountryModel> GetCountryByIdIncludedRegion(int Id)
    {
        var country = (
            await _repository.GetWithIncludesAndConditionAsync(c => c.Id == Id, c => c.Regions)
        )?.FirstOrDefault();
        if (country is not null)
        {
            var countryModel = _mapper.Map<CountryModel>(country);
            return countryModel;
        }
        else
            return default;
    }
}
