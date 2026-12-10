using core.Entities.Accounts.Comapanies;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.Comapanies;

public interface ICompanyRepository : IGenericRepository<Company>
{
    Task<IEnumerable<Company>> GetAllActiveCompaniesAsync(CancellationToken cancellationToken = default);

    Task<Company> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
}
