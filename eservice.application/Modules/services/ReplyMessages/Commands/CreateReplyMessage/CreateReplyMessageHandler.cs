using core.Entities.ReplyMessage;
using core.Models.ReplyMessages;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ReplyMessages.Commands.CreateReplyMessage;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Create;

public class CreateReplyMessageHandler(
    IGenericRepository<ReplyMessage> replyMessageRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CreateReplyMessageCommand, ReplyMessageModel>
{
    public async Task<ReplyMessageModel> Handle(
        CreateReplyMessageCommand request,
        CancellationToken cancellationToken)
    {
        var replyMessage = new ReplyMessage
        {
            InternalMessage = "",
            ExternalMessage = request.replyMessageModel.ExternalMessage,
            RequestNumber = request.replyMessageModel.RequestNumber
        };

        await replyMessageRepository.AddAsync(replyMessage);

        await unitOfWork.SaveChangesAsync();

        return new ReplyMessageModel
        {
            ExternalMessage = replyMessage.ExternalMessage,
            RequestNumber = replyMessage.RequestNumber
        };
    }
}
