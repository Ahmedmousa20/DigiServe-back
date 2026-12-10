using core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.SubLookup.Query;

public record SubLookupByLookupIdQuery(int lookupId) : IRequest<IEnumerable<SubLookupModel>>;
