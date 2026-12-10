using System.Data;
using AutoMapper;
using core.Models.Login;
using Core.Exceptions;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.Authentication.Commands.ChangeUserRoles;
using Services.Error;

namespace services.Modules.Authentication.Commands.UpdateInternalUserProfile;

public class UpdateInternalUserProfileHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IUserContext userContext,
    IMapper mapper,
    IMediator _mediator
) : IRequestHandler<UpdateInternalUserProfileCommand, InternalUserProfileModel>
{
    public async Task<InternalUserProfileModel> Handle(
        UpdateInternalUserProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var user = await userRepository.GetProfileForUpdateAsync(request.Model.FkUserId, cancellationToken);
        if (user.Profile is null)
            throw new NotFoundException("UserProfileNotFound");

        if (request.Model.RolesToUser is not null)
        {
            // The result has to be checked: ChangeUserRolesHandler reports an Identity failure by
            // returning false, and discarding it committed the rest of the update while the roles
            // silently stayed as they were.
            var rolesChanged = await _mediator.Send(
                new ChangeUserRolesCommand(
                    new ChangeUserRolesModel()
                    {
                        FkUserId = request.Model.FkUserId,
                        Email = user.Email,
                        RolesToUser = request.Model.RolesToUser,
                    }
                ),
                cancellationToken
            );
            if (!rolesChanged)
                throw new BusinessValidationException(ErrorMessages.InvalidRoles);
        }

        var profile = user.Profile;
        mapper.Map(request.Model, profile);
        profile.LastUpdateDate = DateTime.UtcNow;
        if (userContext.ProfileId.Exist)
            profile.LastUpdateUserId = userContext.ProfileId.Value;

        // The listing reads the activation flag from the identity account, so both sides have to
        // be kept in sync. Nothing else on the account is editable here.
        mapper.Map(request.Model, user);

        userRepository.Update(user);
        userProfileRepository.Update(profile);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var result = mapper.Map<InternalUserProfileModel>(profile);
        mapper.Map(user, result);
        result.RolesToUser = request.Model.RolesToUser;
        return result;
    }
}
