using core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.SubLookup.Query;

public record ActiveSubLookupByLookupTypeIdQuery(int lookupTypeId) : IRequest<IEnumerable<SubLookupModel>>;
