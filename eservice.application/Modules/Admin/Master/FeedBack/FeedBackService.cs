using AutoMapper;
using core.Entities.Master;
using Core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Service.Admin.Master;

public class FeedBackService(IGenericRepository<FeedBack> repository, IMapper mapper)
    : GenericService<FeedBack, FeedBackModel, IGenericRepository<FeedBack>, FeedBackFilterParams>(
        repository,
        mapper
    ),
        IFeedBackService
{
    public async Task<IEnumerable<FeedBackModel>> SaveBulk(FeedBackModel[] feedBack)
    {
        var toCreate = feedBack.Where(s => s.Id == 0).ToArray();
        var toUpdate = feedBack.Where(s => s.Id != 0).ToArray();

        var results = new List<FeedBackModel>();

        if (toCreate.Any())
        {
            var created = await base.AddRangeAsync(toCreate);
            results.AddRange(created);
        }

        if (toUpdate.Any())
        {
            var updated = await base.UpdateRangeAsync(toUpdate);
            results.AddRange(updated);
        }

        return results;
    }
}
