using core.Entities.Master;
using Core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Service.Admin.Master;

public interface IFeedBackService
    : IGenericService<FeedBack, FeedBackModel, IGenericRepository<FeedBack>, FeedBackFilterParams>
{
    Task<IEnumerable<FeedBackModel>> SaveBulk(FeedBackModel[] feedBack);
}
