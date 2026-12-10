using Core.Models.Admin.Master;
using MediatR;

namespace services.Modules.Admin.Master.Commands;

public sealed record CreateBulkFeedBackCommand(List<FeedBackModel> FeedBacks)
    : IRequest<IEnumerable<FeedBackModel>>;
