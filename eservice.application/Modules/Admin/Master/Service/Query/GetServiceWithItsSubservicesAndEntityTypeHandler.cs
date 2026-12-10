using AutoMapper;
using core.Models.Admin.Master;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using MediatR;

namespace services.Modules.Admin.Master.Service.Query;

public class GetServiceWithItsSubservicesAndEntityTypeHandler(
    IUserContext userContext,
    IServiceRepository serviceRepo,
    ILinkedAccountRepository linkedAccountRepository,
    IMapper mapper
) : IRequestHandler<GetServiceWithItsSubservicesAndEntityTypeQuery, IEnumerable<ServiceModel>>
{
    public async Task<IEnumerable<ServiceModel>> Handle(
        GetServiceWithItsSubservicesAndEntityTypeQuery request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await linkedAccountRepository.FindByConditionAsync(
            x => x.Id == userContext.LinkedAccountId.Value,
            cancellationToken
        );

        if (linkedAccount is null)
            return Enumerable.Empty<ServiceModel>();

        var data = await serviceRepo.GetServiceWithItsSubservicesAndEntityType(
            linkedAccount.EntityTypeId,
            cancellationToken
        );

        return mapper.Map<IEnumerable<ServiceModel>>(data);
    }
}
