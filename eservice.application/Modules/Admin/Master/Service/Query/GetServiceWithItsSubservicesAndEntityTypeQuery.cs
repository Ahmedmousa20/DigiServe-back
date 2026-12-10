using core.Models.Admin.Master;
using MediatR;

namespace services.Modules.Admin.Master.Service.Query;

public class GetServiceWithItsSubservicesAndEntityTypeQuery : IRequest<IEnumerable<ServiceModel>>;
