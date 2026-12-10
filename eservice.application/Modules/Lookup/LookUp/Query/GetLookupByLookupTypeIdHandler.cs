using AutoMapper;
using core.Models.Admin.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using MediatR;

namespace services.Modules.Lookup.LookUp.Query;

public class GetLookupByLookupTypeIdHandler(ILookupRepository lookupRepo, IMapper mapper)
    : IRequestHandler<GetLookupByLookupTypeIdQuery, IEnumerable<LookupModel>>
{
    public async Task<IEnumerable<LookupModel>> Handle(
        GetLookupByLookupTypeIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var data = await lookupRepo.GetLookupByLookUpTypeId(request.Fk_LookTypeId, cancellationToken);
        var dto = mapper.Map<IEnumerable<LookupModel>>(data);
        return dto;
    }
}
