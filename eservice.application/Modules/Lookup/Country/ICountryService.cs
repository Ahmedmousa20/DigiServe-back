using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public interface ICountryService
    : IGenericService<Country, CountryModel, IGenericRepository<Country>, LookupFilterParams>
{
    Task<CountryModel> GetCountryByIdIncludedRegion(int Id);
}
