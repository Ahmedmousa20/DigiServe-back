using AutoMapper;
using core.Models.Accounts.Companies;
using infra.Repository.Modules.Accounts.Comapanies;
using MediatR;

namespace services.Modules.Accounts.Companies.Queries.GetAll;

internal sealed class GetAllActiveCompaniesHandler(ICompanyRepository companyRepository, IMapper mapper) : IRequestHandler<GetAllActiveCompaniesQuery, IEnumerable<ListCompanyModel>>
{
    public async Task<IEnumerable<ListCompanyModel>> Handle(GetAllActiveCompaniesQuery request, CancellationToken cancellationToken)
    {
        var companies = await companyRepository.GetAllActiveCompaniesAsync(cancellationToken);
        return mapper.Map<List<ListCompanyModel>>(companies);
    }
}
