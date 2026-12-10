using core.Entities.Master;
using core.Models.Admin.Master;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetServiceEntityTypesWithServiceHandler
    : IRequestHandler<GetServiceEntityTypesWithServiceByEntityTypeIdQuery, List<ServiceEntityTypeModel>>
{
    private readonly ApplicationDBContext _context;

    public GetServiceEntityTypesWithServiceHandler(ApplicationDBContext context)
    {
        _context = context;
    }
    public async Task<List<ServiceEntityTypeModel>> Handle(

        GetServiceEntityTypesWithServiceByEntityTypeIdQuery request,
        CancellationToken ct)
    {
        return await (
            from set in _context.Set<ServiceEntityType>().AsNoTracking()
            join s in _context.Set<core.Entities.Master.Service>().AsNoTracking()
                on set.FkServiceId equals s.Id
            where set.FkEntityTypeId == request.EntityTypeId
                  && s.ParentServiceId.HasValue
            select new ServiceEntityTypeModel
            {
                FkServiceId = set.FkServiceId,
                FkEntityTypeId = set.FkEntityTypeId,
            }
        ).ToListAsync(ct);
    }
}
