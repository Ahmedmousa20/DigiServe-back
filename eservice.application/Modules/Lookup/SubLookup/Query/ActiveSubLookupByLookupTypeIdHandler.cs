using AutoMapper;
using core.Models.Admin.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using MediatR;

namespace services.Modules.Lookup.SubLookup.Query;

public class ActiveSubLookupByLookupTypeIdHandler(ISubLookupRepository SubLookupRepository, IMapper mapper)
    : IRequestHandler<ActiveSubLookupByLookupTypeIdQuery, IEnumerable<SubLookupModel>>
{
    public async Task<IEnumerable<SubLookupModel>> Handle(
        ActiveSubLookupByLookupTypeIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var subLookups = await SubLookupRepository.GetActiveSubLookupByLookupTypeId(
            request.lookupTypeId,
            cancellationToken
        );
        return mapper.Map<IEnumerable<SubLookupModel>>(subLookups);
    }
}
