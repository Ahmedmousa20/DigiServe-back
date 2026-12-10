using System.Data;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.User;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using services.Modules.Authentication.Commands.ConfirmChangePassword;

namespace services.Modules.Authentication.Commands.ChangeOtherPassword;

internal class ChangeOtherPasswordHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IPasswordHasher<ApplicationUser> passwordHasher
) : IRequestHandler<ChangeOtherPasswordCommand, bool>
{
    public async Task<bool> Handle(ChangeOtherPasswordCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var user = await userRepository.GetByEmailAsync(request.Model.Email, cancellationToken);

        user.PasswordHash = passwordHasher.HashPassword(user, request.Model.NewPassword);

        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
