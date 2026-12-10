using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class RoleActionDefaultService
    : GenericService<
        RoleActionDefault,
        RoleActionDefaultModel,
        IGenericRepository<RoleActionDefault>,
        LookupFilterParams
    >,
        IRoleActionDefaultService
{
    private readonly IGenericRepository<RoleActionDefault> _repository;

    public RoleActionDefaultService(
        IGenericRepository<RoleActionDefault> repository,
        IMapper mapper
    )
        : base(repository, mapper)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RoleActionDefaultModel>> GetAllByRoleIdAsync(string RoleId)
    {
        var entities = await _repository.FindByConditionAsync(r => r.FkRoleId == RoleId);
        return entities.Select(ConvertToDto);
    }
}
