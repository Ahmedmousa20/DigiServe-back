using core.Entities.ReplyMessage;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;

namespace infra.Repository.Modules.Services.ReplyMessages;

public class ReplyMessageRepository : GenericRepository<ReplyMessage>, IReplyMessageRepository
{
    public ReplyMessageRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<ReplyMessage> GetLastReplyMessage(string requestNumber)
    {
        return context
            .ReplyMessages.Where(x => x.RequestNumber == requestNumber)
            .OrderBy(x => x.CreationDate)
            .LastOrDefault();
    }
}
