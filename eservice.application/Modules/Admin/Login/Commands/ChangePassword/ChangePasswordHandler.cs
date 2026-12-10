using System.Data;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.User;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace services.Modules.Admin.Login.Commands.ChangePassword;

internal sealed class ChangePasswordHandler(
    IUserRepository userRepository,
    IUserContext userContext,
    IUnitOfWork unitOfWork,
    IPasswordHasher<ApplicationUser> passwordHasher
) : IRequestHandler<ChangePasswordCommand>
{
    public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var user = await userRepository.GetByIdAsyncForStringKeys(userContext.UserId.Value);
        user.PasswordHash = passwordHasher.HashPassword(user, request.Model.NewPassword);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
