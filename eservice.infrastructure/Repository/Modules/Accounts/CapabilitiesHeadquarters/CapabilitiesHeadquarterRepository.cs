using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Extensions;
using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.CapabilitiesHeadquarters;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;

public sealed class CapabilitiesHeadquarterRepository
    : GenericRepository<CapabilitiesHeadquarter>,
        ICapabilitiesHeadquarterRepository
{
    public CapabilitiesHeadquarterRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IReadOnlyCollection<ListCapabilitiesHeadquartersModel>> ListAsync(
        PagingAndSortingParams pagingAndSortingParams,
        CapabilitiesHeadquarterFilterParams capabilitiesHeadquarterFilterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<CapabilitiesHeadquarter>().AsNoTracking().AsQueryable();
        if (
            capabilitiesHeadquarterFilterParams.HasValue()
            && capabilitiesHeadquarterFilterParams.FkCityId.HasValue
            && capabilitiesHeadquarterFilterParams.FkLocationCategoryId.HasValue
        )
        {
            query = query.Where(x =>
                x.FKCityId == capabilitiesHeadquarterFilterParams.FkCityId.Value
                && x.FKCategoryId == capabilitiesHeadquarterFilterParams.FkLocationCategoryId.Value
            );
        }

        //query = query.Paginate(pagingAndSortingParams.PageNumber, pagingAndSortingParams.PageSize);
        return await query
            .Select(x => new ListCapabilitiesHeadquartersModel
            {
                Id = x.Id,
                FKCityId = x.FKCityId,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                TotalArea = x.TotalArea != null ? x.TotalArea.Value : 0,
            })
            .ToListAsync(cancellationToken);
    }

    public Task<CapabilitiesHeadquarter> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    ) =>
        context
            .CapabilitiesHeadquarters.AsNoTracking()
            .Where(x => x.FkLinkedAccountId == linkedAccountId)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(x => x.City)
            .Include(x => x.Type)
            .Include(x => x.SubCategory)
            .Include(x => x.Category)
            .Include(X => X.Ownership)
            .Include(x => x.Halls)
            .ThenInclude(x => x.HallGalleries)
            .Include(x => x.Ownership)
            .FirstAsync(cancellationToken);

    public Task<CapabilitiesHeadquarter> GetByIdWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default
    ) =>
        context
            .CapabilitiesHeadquarters.AsNoTracking()
            .Where(x => x.Id == id)
            .Include(x => x.LinkedAccount)
            .Include(x => x.City)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<CapabilitiesHeadquarter> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        context
            .CapabilitiesHeadquarters.AsNoTracking()
            .Where(x => x.LinkedAccount.RequestNumber == requestNumber)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(x => x.City)
            .Include(x => x.Type)
            .Include(x => x.SubCategory)
            .Include(x => x.Category)
            .Include(X => X.Ownership)
            .Include(x => x.Halls)
            .ThenInclude(x => x.HallGalleries)
            .Include(x => x.Ownership)
            .FirstAsync(cancellationToken);

    public async Task<double> GetLocationTotalAreaByIdAsync(
        int locationId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .CapabilitiesHeadquarters.Where(x => x.Id == locationId)
            .Select(x => x.TotalArea)
            .FirstOrDefaultAsync(cancellationToken) ?? 0;
}
