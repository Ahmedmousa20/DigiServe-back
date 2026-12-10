using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class NationalityService
    : GenericService<
        Nationality,
        NationalityModel,
        IGenericRepository<Nationality>,
        LookupFilterParams
    >,
        INationalityService
{
    public NationalityService(IGenericRepository<Nationality> repository, IMapper mapper)
        : base(repository, mapper) { }
}
