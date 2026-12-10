using AutoMapper;
using core.Models.Admin.Master;
using infra.Repository.Modules.Admin.Master.Service;
using MediatR;

namespace services.Modules.Admin.Master.Service.Query;

public class GetSupportServiceByEntityTypeIdHandler(IServiceRepository serviceRepo, IMapper mapper)
    : IRequestHandler<GetSupportServiceByEntityTypeIdQuery, IEnumerable<SupportServiceModel>>
{
    public async Task<IEnumerable<SupportServiceModel>> Handle(
        GetSupportServiceByEntityTypeIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var data = await serviceRepo.GetSupportServiceByEntityTypeId(request.FkEntityTypeId);
        var dto = mapper.Map<IEnumerable<SupportServiceModel>>(data);
        return dto;
    }
}
