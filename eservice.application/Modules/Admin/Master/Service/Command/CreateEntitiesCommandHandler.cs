using core.Entities.Master;
using core.Models.Admin.Master;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace core.Features.Master.ServiceEntityTypes.Commands;

public class BulkCreateServiceEntityTypeHandler
    : IRequestHandler<BulkCreateServiceEntityTypeCommand, List<ServiceEntityTypeModel>>
{
    private readonly ApplicationDBContext _context;

    public BulkCreateServiceEntityTypeHandler(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<ServiceEntityTypeModel>> Handle(
        BulkCreateServiceEntityTypeCommand request,
        CancellationToken ct)
    {
        var models = request.Models;

        if (models is null || models.Count == 0)
            throw new ArgumentException("Request body must be a non-empty array.");

        // 1) Normalize + dedupe input (avoid inserting duplicates from the request itself)
        var inputKeys = models
            .Select(m => new { m.FkServiceId, m.FkEntityTypeId })
            .Distinct()
            .ToList();

        // 2) Find existing rows in DB for those keys (JOIN avoids the EF translation error)
        var existingKeys = await (
            from db in _context.Set<ServiceEntityType>().AsNoTracking()
            join k in inputKeys
                on new { db.FkServiceId, db.FkEntityTypeId }
                equals new { k.FkServiceId, k.FkEntityTypeId }
            select new { db.FkServiceId, db.FkEntityTypeId }
        ).ToListAsync(ct);

        var existingSet = existingKeys
            .Select(x => (x.FkServiceId, x.FkEntityTypeId))
            .ToHashSet();

        // 3) Build entities to insert only (skip ones already in DB)
        var entitiesToInsert = models
            .Where(m => !existingSet.Contains((m.FkServiceId, m.FkEntityTypeId)))
            .Select(m => new ServiceEntityType
            {
                FkServiceId = m.FkServiceId,
                FkEntityTypeId = m.FkEntityTypeId
            })
            .ToList();

        if (entitiesToInsert.Count > 0)
        {
            await _context.Set<ServiceEntityType>().AddRangeAsync(entitiesToInsert, ct);
            await _context.SaveChangesAsync(ct);
        }

        // 4) Return what got inserted (or return all models if you prefer)
        var insertedModels = entitiesToInsert
            .Select(e => new ServiceEntityTypeModel
            {
                FkServiceId = e.FkServiceId,
                FkEntityTypeId = e.FkEntityTypeId
            })
            .ToList();

        return insertedModels;
    }
}
