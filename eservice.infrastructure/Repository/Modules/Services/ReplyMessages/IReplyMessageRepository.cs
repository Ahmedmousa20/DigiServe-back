using core.Entities.ReplyMessage;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.ReplyMessages;

public interface IReplyMessageRepository : IGenericRepository<ReplyMessage>
{
    Task<ReplyMessage> GetLastReplyMessage(string requestNumber);
}
