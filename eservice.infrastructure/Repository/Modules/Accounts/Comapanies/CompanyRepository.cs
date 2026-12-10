using core.Entities.Accounts.Comapanies;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Accounts.Comapanies;

public sealed class CompanyRepository : GenericRepository<Company>, ICompanyRepository
{
    public CompanyRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IEnumerable<Company>> GetAllActiveCompaniesAsync(CancellationToken cancellationToken = default)
    {
        return await context.LinkedAccounts.AsNoTracking().Where(x => x.StatusId == (int)LinkedAccountStatus.LinkedAccount).Include(x => x.Company)
.Where(x => x.Company != null)
.Select(x => x.Company).ToListAsync(cancellationToken);
    }

    public Task<Company> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default) =>
        context
            .LinkedAccounts.AsNoTracking()
            .Where(x => x.RequestNumber == requestNumber && x.Company != null)
            .Include(x => x.Company)
            .Select(x => x.Company)
            .FirstAsync(cancellationToken);
}
