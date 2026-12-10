using core.Models.Admin.Master;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;


namespace api.Controllers.Modules.Master;

[Route("api/service_entity_type")]
[ApiController]
public class ServiceEntityTypeController(IMediator mediator, ApplicationDBContext context)
    : GenericController<ServiceEntityType, ServiceEntityTypeModel, BaseFilterParams>(mediator)
{
    private readonly ApplicationDBContext _context = context;

    [AllowAnonymous]
    // POST api/service_entity_type/bulk
    [HttpPost("bulk")]
    public async Task<IActionResult> PostBulkAsync(
    [FromBody] List<ServiceEntityTypeModel> models,
    CancellationToken ct)
    {
        if (models is null || models.Count == 0)
            return BadRequest("Request body must be a non-empty array.");

        var serviceIds = models
            .Select(x => x.FkEntityTypeId)
            .Distinct()
            .ToList();
        //delete dublicat

        var newEntities = models
            .GroupBy(x => new { x.FkServiceId, x.FkEntityTypeId })
            .Select(g => new ServiceEntityType
            {
                FkServiceId = g.Key.FkServiceId,
                FkEntityTypeId = g.Key.FkEntityTypeId
            })
            .ToList();

        await using var tx = await _context.Database.BeginTransactionAsync(ct);


        await _context.Set<ServiceEntityType>()
            .Where(x => serviceIds.Contains(x.FkEntityTypeId))
            .ExecuteDeleteAsync(ct);

        // 4) Insert new rows
        await _context.Set<ServiceEntityType>().AddRangeAsync(newEntities, ct);
        await _context.SaveChangesAsync(ct);

        await tx.CommitAsync(ct);

        return Ok(newEntities);
    }




    [HttpGet("getServicesByEntityType")]
    public async Task<IActionResult> getServicesByEntityType(
        [FromQuery] int entityTypeId,
        CancellationToken ct)
    {
        var data = await _mediator.Send(
            new GetServiceEntityTypesWithServiceByEntityTypeIdQuery(entityTypeId),
            ct
        );

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: data));
    }





    //public async Task<IActionResult> PostBulkAsync(
    //[FromBody] List<ServiceEntityTypeModel> models,
    //CancellationToken ct)
    //{
    //    if (models is null || models.Count == 0)
    //        return BadRequest("Request body must be a non-empty array.");

    //    var result = await mediator.Send(new BulkCreateServiceEntityTypeCommand(models), ct);
    //    return Ok(result);
    //}


}
