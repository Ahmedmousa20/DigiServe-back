using System.Data;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.InternalUserProfile;
using infra.Repository.Modules.Authentication.User;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Authentication.Commands.UserActivation;

internal class UserActivationHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IInternalUserProfileRepository internalUserProfileRepository
) : IRequestHandler<UserActivationCommand, bool>
{
    public async Task<bool> Handle(UserActivationCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var profile = await internalUserProfileRepository.FindByConditionAsync(
            u => u.Email == request.Model.Email,
            cancellationToken
        );
        ApplicationUser user = await userRepository.GetByEmailAsync(request.Model.Email, cancellationToken);

        profile.IsActive = request.Model.isActive;
        user.IsActive = request.Model.isActive;
        userRepository.Update(user);
        internalUserProfileRepository.Update(profile);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
