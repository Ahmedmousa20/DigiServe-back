using System.Data;
using infra.Repository.Modules.Orders;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Commands.ToggleLinkedAccountServiceSuspensionCommand;

public sealed class ToggleLinkedAccountServiceSuspensionHandler(
    IUnitOfWork unitOfWork,
    ILinkedAccountRepository linkedAccountRepository
) : IRequestHandler<ToggleLinkedAccountServiceSuspensionCommand, bool>
{
    public async Task<bool> Handle(
        ToggleLinkedAccountServiceSuspensionCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var linkedAccount = await linkedAccountRepository.GetByIdAsync(request.Id);

        //if (linkedAccount is null)
        //    throw new KeyNotFoundException($"Linked account with ID {request.Id} not found.");

        linkedAccount.IsServiceSuspended = !linkedAccount.IsServiceSuspended;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return linkedAccount.IsServiceSuspended;
    }
}
