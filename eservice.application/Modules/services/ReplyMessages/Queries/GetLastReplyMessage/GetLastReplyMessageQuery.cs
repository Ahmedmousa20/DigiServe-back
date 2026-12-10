using core.Models.ReplyMessages;
using MediatR;

namespace services.Modules.services.ReplyMessages.Queries.GetLastReplyMessage;

public sealed record GetLastReplyMessageQuery(string requestNumber) : IRequest<ReplyMessageModel>;
