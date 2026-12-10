using System.Data;
using AutoMapper;
using Core.Models.Login;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Admin.Login.Commands.Update;

internal sealed class UpdateUserProfileHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IUserContext userContext,
    IMapper mapper,
    IMediator _mediator
) : IRequestHandler<UpdateUserProfileCommand, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(
        UpdateUserProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var user = await userRepository.GetProfileForUpdateAsync(
            userContext.UserId.Value,
            cancellationToken
        );

        if (user.PhoneNumber != request.Model.PhoneNumber)
        {
            user.Profile.IsPhoneVerified = false;
        }
        if (user.Email != request.Model.Email)
        {
            user.Profile.IsEmailVerified = false;
        }
        user.Profile.FullNameEn = request.Model.FullNameEn;
        user.Profile.FullNameAr = request.Model.FullNameAr;
        user.Profile.Email = request.Model.Email;
        user.Profile.PhoneNumber = request.Model.PhoneNumber;
        user.Profile.Phone = request.Model.Phone;
        user.PhoneNumber = request.Model.PhoneNumber;

        user.Profile.LastUpdateDate = DateTime.UtcNow;
        userRepository.Update(user);
        userProfileRepository.Update(user.Profile);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return mapper.Map<UserProfileModel>(user);
    }
}
