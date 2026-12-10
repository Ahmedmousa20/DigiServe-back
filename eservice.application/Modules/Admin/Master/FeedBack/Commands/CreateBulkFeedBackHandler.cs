using AutoMapper;
using core.Entities.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Admin.Master.Commands;

internal sealed class CreateBulkFeedBackHandler(
    IGenericRepository<FeedBack> feedBackRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<CreateBulkFeedBackCommand, IEnumerable<FeedBackModel>>
{
    public async Task<IEnumerable<FeedBackModel>> Handle(
        CreateBulkFeedBackCommand request,
        CancellationToken cancellationToken
    )
    {
        var toCreate = request.FeedBacks.Where(s => s.Id == 0);
        var toUpdate = request.FeedBacks.Where(s => s.Id != 0);

        var results = new List<FeedBackModel>();

        if (toCreate.Any())
        {
            var created = await feedBackRepository.AddRangeAsync(
                mapper.Map<List<FeedBack>>(toCreate)
            );
            results.AddRange(mapper.Map<List<FeedBackModel>>(created));
        }

        if (toUpdate.Any())
        {
            var updated = await feedBackRepository.UpdateRange(
                mapper.Map<List<FeedBack>>(toUpdate)
            );
            results.AddRange(mapper.Map<List<FeedBackModel>>(updated));
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return results;
    }
}
