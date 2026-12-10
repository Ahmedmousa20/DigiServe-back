using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using Core.FilterParamsModels;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;

public sealed class ProfessionalScientificHealthAssociationRepository
    : GenericRepository<ProfessionalScientificHealthAssociation>,
        IProfessionalScientificHealthAssociationRepository
{
    public ProfessionalScientificHealthAssociationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IReadOnlyCollection<ListProfessionalScientificHealthAssociationsModel>> ListAsync(
        PagingAndSortingParams pagingAndSortingParams,
        BaseFilterParams BaseFilterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<ProfessionalScientificHealthAssociation>().AsNoTracking().AsQueryable();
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
            .Select(x => new ListProfessionalScientificHealthAssociationsModel
            {
                Id = x.Id,
                City = x.City,
                AssociationName = x.AssociationName,
            })
            .ToListAsync(cancellationToken);
    }

    public Task<ProfessionalScientificHealthAssociation> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    ) =>
        context
            .ProfessionalScientificHealthAssociations.AsNoTracking()
            .Where(x => x.FkLinkedAccountId == linkedAccountId)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(X => X.Ownership)
            .FirstAsync(cancellationToken);

    public Task<ProfessionalScientificHealthAssociation> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        context
            .ProfessionalScientificHealthAssociations.AsNoTracking()
            .Where(x => x.LinkedAccount.RequestNumber == requestNumber)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(X => X.Ownership)
            .FirstAsync(cancellationToken);
}
