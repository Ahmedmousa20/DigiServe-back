using AutoMapper;
using core.Entities.Master;
using Core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Services.Generic;

namespace Service.Admin.Master;

public class RateService(IGenericRepository<Rate> repository, IMapper mapper)
    : GenericService<Rate, RateModel, IGenericRepository<Rate>, RateFilterParams>(
        repository,
        mapper
    ),
        IRateService
{
    public async Task<object> GetRateStatisticsAsync(DateTime? creationDate)
    {
        var query = repository.GetAll();

        // Apply condition only if creationDate is provided
        if (creationDate.HasValue)
        {
            query = query.Where(r => r.CreationDate.Date == creationDate.Value.Date);
        }
        var stats = await query
            .GroupBy(r => 1)
            .Select(g => new
            {
                excellentRate = g.Count(r => r.RateNumber == 5),
                veryGood = g.Count(r => r.RateNumber == 4),
                good = g.Count(r => r.RateNumber == 3),
                intermediate = g.Count(r => r.RateNumber == 2),
                poor = g.Count(r => r.RateNumber == 1),
            })
            .FirstOrDefaultAsync();

        return stats
            ?? new
            {
                excellentRate = 0,
                veryGood = 0,
                good = 0,
                intermediate = 0,
                poor = 0,
            };
    }
}
