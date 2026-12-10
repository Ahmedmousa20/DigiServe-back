using AutoMapper;
using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Generic;

namespace Services.Admin.Master;

public class TermsAndConditionsService(
    IGenericRepository<TermsAndConditions> repository,
    IMapper mapper,
    ApplicationDBContext _context
)
    : GenericService<
        TermsAndConditions,
        TermsAndConditionsModel,
        IGenericRepository<TermsAndConditions>,
        TermsAndConditionsFilterParams
    >(repository, mapper),
        ITermsAndConditionsService
{
    public async Task<List<TermsAndConditionsModel>> GetActiveTermsAndCondition(bool? IsActive)
    {
        var TermsAndConditions = await _context
            .TermsAndConditions.Where(ms => ms.IsActive == IsActive)
            .ToListAsync();
        var TermsAndConditionsModel = mapper.Map<List<TermsAndConditionsModel>>(TermsAndConditions);
        return TermsAndConditionsModel;
    }
}
