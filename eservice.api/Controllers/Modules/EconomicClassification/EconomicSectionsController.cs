using core.Entities.EconomicClassification;
using core.FilterParamsModels.EconomicClassification;
using core.Models.EconomicClassification;

namespace api.Controllers.Modules.EconomicClassification;

[Route("api/[controller]")]
[ApiController]
public class EconomicSectionsController(IMediator mediator)
    : GenericController<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>(mediator) { }
