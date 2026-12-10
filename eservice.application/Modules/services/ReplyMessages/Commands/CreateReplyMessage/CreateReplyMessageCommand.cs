using core.Models.ReplyMessages;
using MediatR;

namespace services.Modules.services.ReplyMessages.Commands.CreateReplyMessage;

public sealed record CreateReplyMessageCommand(ReplyMessageModel replyMessageModel)
    : IRequest<ReplyMessageModel>;
