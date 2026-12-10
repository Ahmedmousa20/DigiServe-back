using core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.LookUp.Query;

public record GetLookupByLookupTypeIdQuery(int Fk_LookTypeId) : IRequest<IEnumerable<LookupModel>>;
