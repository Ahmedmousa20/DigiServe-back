using core.Entities.Accounts.CharitableOrganizations;
using Core.FilterParamsModels;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.CharitableOrganizations;

public sealed class CharitableOrganizationsRepository
    : GenericRepository<CharitableOrganization>,
        ICharitableOrganizationsRepository
{
    public CharitableOrganizationsRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IReadOnlyCollection<ListCharitableOrganizationsModel>> ListAsync(
        PagingAndSortingParams pagingAndSortingParams,
        BaseFilterParams BaseFilterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<CharitableOrganization>().AsNoTracking().AsQueryable();
        //if (
        //    BaseFilterParams.HasValue()
        //    && BaseFilterParams.FkCityId.HasValue
        //    && BaseFilterParams.FkLocationCategoryId.HasValue
        //)
        //{
        //    query = query.Where(x =>
        //        x.FKCityId == BaseFilterParams.FkCityId.Value
        //        || x.FKCategoryId == BaseFilterParams.FkLocationCategoryId.Value
        //    );
        //}

        //query = query.Paginate(pagingAndSortingParams.PageNumber, pagingAndSortingParams.PageSize);
        return await query
            .Select(x => new ListCharitableOrganizationsModel
            {
                Id = x.Id,
                City = x.City,
                AssociationName = x.AssociationName,
            })
            .ToListAsync(cancellationToken);
    }

    public Task<CharitableOrganization> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    ) =>
        context
            .charitableOrganizations.AsNoTracking()
            .Where(x => x.FkLinkedAccountId == linkedAccountId)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(X => X.Ownership)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<CharitableOrganization> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        context
            .charitableOrganizations.AsNoTracking()
            .Where(x => x.LinkedAccount.RequestNumber == requestNumber)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(X => X.Ownership)
            .FirstOrDefaultAsync(cancellationToken);
}
