using core.Models.Admin.Master;
using MediatR;

namespace services.Modules.Admin.Master.Service.Query;

public record GetSupportServiceByEntityTypeIdQuery(int FkEntityTypeId) : IRequest<IEnumerable<SupportServiceModel>>;
