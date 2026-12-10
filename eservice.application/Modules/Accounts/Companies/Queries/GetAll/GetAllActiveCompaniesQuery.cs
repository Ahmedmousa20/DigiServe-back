using core.Models.Accounts.Companies;
using MediatR;

namespace services.Modules.Accounts.Companies.Queries.GetAll;

public sealed record GetAllActiveCompaniesQuery() : IRequest<IEnumerable<ListCompanyModel>>;
