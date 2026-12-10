using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public interface IRoleActionDefaultService
    : IGenericService<
        RoleActionDefault,
        RoleActionDefaultModel,
        IGenericRepository<RoleActionDefault>,
        LookupFilterParams
    >
{
    Task<IEnumerable<RoleActionDefaultModel>> GetAllByRoleIdAsync(string RoleId);
}
