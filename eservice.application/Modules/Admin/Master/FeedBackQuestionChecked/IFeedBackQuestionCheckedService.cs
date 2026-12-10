using core.Entities.Master;
using Core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Service.Admin.Master;

public interface IFeedBackQuestionCheckedService
    : IGenericService<
        FeedBackQuestionChecked,
        FeedBackQuestionCheckedModel,
        IGenericRepository<FeedBackQuestionChecked>,
        FeedBackQuestionCheckedFilterParams
    > { }
