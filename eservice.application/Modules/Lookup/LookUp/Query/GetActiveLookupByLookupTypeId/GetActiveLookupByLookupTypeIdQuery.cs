using core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.LookUp.Query.GetActiveLookupByLookupTypeId;

public record GetActiveLookupByLookupTypeIdQuery(int Fk_LookTypeId) : IRequest<IEnumerable<LookupModel>>;
