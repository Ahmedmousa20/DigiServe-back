using System.Data;
using AutoMapper;
using Core.Exceptions;
using Core.Models.Auth;
using Core.Models.Login;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Services.Error;

namespace services.Modules.Authentication.Commands.AddUserProfile;

public sealed class AddUserProfileHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IUserContext userContext,
    UserManager<ApplicationUser> userManager,
    IUserProfileRepository userProfileRepository,
    IMapper mapper,
    IMediator _mediator
) : IRequestHandler<AddUserProfileCommand, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(AddUserProfileCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = request.Model.UserName,
            Email = request.Model.Email,
            IsActive = (bool)request.Model.IsActive,
        };

        IdentityResult netUserResult = await userManager.CreateAsync(user, request.Model.Password);
        await userManager.AddToRolesAsync(user, request.Model.RolesToUser);
        if (!netUserResult.Succeeded)
        {
            var errors = string.Join(", ", netUserResult.Errors.Select(e => e.Description));
            throw new ExternalServiceException(ErrorMessages.UserCreationFailed);
        }

        //UserProfile profileResult = await userProfileRepository.AddAsync(mapper.Map<UserProfile>(request.Model));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return request.Model;
    }
}
