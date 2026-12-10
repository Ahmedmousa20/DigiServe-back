using AutoMapper;
using core.Models.Orders;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Comapanies;
using MediatR;

namespace services.Modules.Accounts.Companies.Queries.GetByRequestNumber;

internal sealed class GetCompanyByRequestNumberHandler(ICompanyRepository companyRepository, IMapper mapper)
    : IRequestHandler<GetCompanyByRequestNumberQuery, ApiResponse<CompanyModel>>
{
    public async Task<ApiResponse<CompanyModel>> Handle(
        GetCompanyByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var company = await companyRepository.GetByRequestNumberAsync(request.RequestNumber, cancellationToken);
        return ApiResponse<CompanyModel>.Success(mapper.Map<CompanyModel>(company));
    }
}
