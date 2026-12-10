using AutoMapper;
using core.Models.Admin.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using MediatR;

namespace services.Modules.Lookup.LookUp.Query.GetActiveLookupByLookupTypeId;

public class GetActiveLookupByLookupTypeIdHandler(ILookupRepository lookupRepo, IMapper mapper)
    : IRequestHandler<GetActiveLookupByLookupTypeIdQuery, IEnumerable<LookupModel>>
{
    public async Task<IEnumerable<LookupModel>> Handle(
        GetActiveLookupByLookupTypeIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var data = await lookupRepo.GetActiveLookupByLookUpTypeId(request.Fk_LookTypeId, cancellationToken);
        var dto = mapper.Map<IEnumerable<LookupModel>>(data);
        return dto;
    }
}
