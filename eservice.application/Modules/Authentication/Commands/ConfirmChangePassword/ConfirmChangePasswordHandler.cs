using System.Data;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.User;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using static core.Enum.Enum;

namespace services.Modules.Authentication.Commands.ConfirmChangePassword;

public sealed class ConfirmChangePasswordHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IPasswordHasher<ApplicationUser> passwordHasher
) : IRequestHandler<ConfirmChangePasswordCommand, bool>
{
    public async Task<bool> Handle(ConfirmChangePasswordCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var user =
            request.Model.OtpType == OTP_TYPE.EMAIL
                ? await userRepository.GetByEmailAsync(request.Model.Email, cancellationToken)
                : await userRepository.GetByPhoneAsync(request.Model.Phone, cancellationToken);

        user.PasswordHash = passwordHasher.HashPassword(user, request.Model.NewPasword);

        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
