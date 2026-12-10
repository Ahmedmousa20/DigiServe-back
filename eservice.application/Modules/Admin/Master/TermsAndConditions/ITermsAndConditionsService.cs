using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public interface ITermsAndConditionsService
    : IGenericService<
        TermsAndConditions,
        TermsAndConditionsModel,
        IGenericRepository<TermsAndConditions>,
        TermsAndConditionsFilterParams
    >
{
    Task<List<TermsAndConditionsModel>> GetActiveTermsAndCondition(bool? IsActive);
}
