using AutoMapper;
using core.Entities.Master;
using Core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Service.Admin.Master;

public class FeedBackQuestionCheckedService(
    IGenericRepository<FeedBackQuestionChecked> repository,
    IMapper mapper
)
    : GenericService<
        FeedBackQuestionChecked,
        FeedBackQuestionCheckedModel,
        IGenericRepository<FeedBackQuestionChecked>,
        FeedBackQuestionCheckedFilterParams
    >(repository, mapper),
        IFeedBackQuestionCheckedService { }
