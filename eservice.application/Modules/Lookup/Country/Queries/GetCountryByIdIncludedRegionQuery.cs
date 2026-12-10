using Core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.Country.Queries;

public sealed record GetCountryByIdIncludedRegionQuery(int Id) : IRequest<CountryModel>;
