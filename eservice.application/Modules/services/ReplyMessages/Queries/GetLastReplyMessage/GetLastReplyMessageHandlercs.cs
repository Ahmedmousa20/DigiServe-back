using AutoMapper;
using core.Models.ReplyMessages;
using infra.Repository.Modules.Services.ReplyMessages;
using MediatR;

namespace services.Modules.services.ReplyMessages.Queries.GetLastReplyMessage;

public class GetLastReplyMessageHandlercs(IReplyMessageRepository replyMessageRepository, IMapper mapper)
    : IRequestHandler<GetLastReplyMessageQuery, ReplyMessageModel>
{
    public async Task<ReplyMessageModel> Handle(GetLastReplyMessageQuery request, CancellationToken cancellationToken)
    {
        var result = await replyMessageRepository.GetLastReplyMessage(request.requestNumber);

        return mapper.Map<ReplyMessageModel>(result);
    }
}
