using AutoMapper;
using core.Models.Admin.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using MediatR;

namespace services.Modules.Lookup.SubLookup.Query;

public class SubLookupByLookupIdHandler(ISubLookupRepository SubLookupRepository, IMapper mapper)
    : IRequestHandler<SubLookupByLookupIdQuery, IEnumerable<SubLookupModel>>
{
    public async Task<IEnumerable<SubLookupModel>> Handle(
        SubLookupByLookupIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var status = await SubLookupRepository.GetSubLookupByLookId(request.lookupId, cancellationToken);
        return mapper.Map<IEnumerable<SubLookupModel>>(status);
    }
}
