using AutoMapper;
using Core.Entities.Auth;
using core.Entities.Auth;
using Core.Exceptions;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.InternalUserProfile;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserAuditing;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Services.Error;
using Services.JwtSetting;
using services.Modules.Authentication.Commands.LoginInternal;

namespace services.Modules.Authentication.Commands.Login;

internal sealed class LoginInternalHandler(
    UserManager<ApplicationUser> _userManager,
    IGenericRepository<InternalUserProfile> _internalUserProfile,
    SignInManager<ApplicationUser> _signInManager,
    RoleManager<ApplicationRole> roleManager,
    IInternalUserProfileRepository internalUserProfileRepository,
    IRoleRepository roleRepository,
    IGenericRepository<Privilege> privilegeRepository,
    IUserAuditingRepository userAuditingRepository,
    IGenericRepository<UserSecurity> userSecurityRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IUserContext userContext,
    IUserRepository userRepository
) : IRequestHandler<LoginInternalCommand, AuthModel>
{
    public async Task<AuthModel> Handle(LoginInternalCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.Model.UserName, cancellationToken);
        if (user == null)
            throw new AuthenticationException(ErrorMessages.UserNameOrPasswordInvalid);
        var userProfile = await internalUserProfileRepository.LoadInternalUserProfileAsync(user.Id, cancellationToken);

        if (userProfile == null)
            throw new ForbiddenException("AUTH_INVALID_CREDENTIALS");
        AuthModel authModel = null;
        await UpdateUserAuditingAndSecurity(user, userContext.RemoteIp.Value);
        await GenerateAuthCookies(user, 0, 0);
        authModel = await GenerateAuthResponse(user, userProfile);
        return authModel;
    }

    async Task GenerateAuthCookies(ApplicationUser user, int? linkedAccountId = 0, int? companyId = 0)
    {
        var userMap = mapper.Map<ApplicationUser>(user);
        var linkId = linkedAccountId.HasValue ? linkedAccountId.Value : 0;
        var compId = companyId.HasValue ? companyId.Value : 0;
        var accessToken = await tokenService.CreateAccessTokenAsync(
            userMap,
            applicationType: "INTERNAL",
            linkedAccount: linkId,
            companyId: compId
        );

        var refreshJti = Guid.NewGuid().ToString();
        var refreshToken = await tokenService.CreateRefreshToken(
            refreshJti,
            userMap,
            currentLinkedAccountId: linkId,
            currentCompanyId: compId
        );
        var userToken = await tokenService.CreateUserDataTokenAsync(userMap, linkedAccount: linkId, companyId: compId);
        tokenService.SetAuthCookies(accessToken.ToString(), refreshToken, refreshJti, userToken);
    }

    async Task<AuthModel> GenerateAuthResponse(ApplicationUser user, InternalUserProfile? userProfile = null)
    {
        var userMap = mapper.Map<ApplicationUser>(user);
        var jwtSecurityToken = await tokenService.CreateAccessTokenAsync(userMap, "INTERNAL", 0, 0);
        var RoleObj = await roleRepository.GetByIdAsyncForStringKeys(user.Auditing?.RoleId ?? string.Empty);
        if (userProfile == null)
        {
            throw new NotFoundException("AUTH_INVALID_CREDENTIALS");
        }
        var roleNames = await _userManager.GetRolesAsync(user);

        var roles = await roleRepository.GetRolesByNamesAsync(roleNames);
        return new AuthModel
        {
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = null,
            RoleId = RoleObj?.Id ?? default,
            RoleName = RoleObj?.RoleName ?? default,
            RoleNameAr = RoleObj?.RoleNameAr ?? default,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = user.LockoutEnd,
            Privileges = (
                await privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == userProfile.Id)
            ).ToList(),
            Roles = roles.ToList(),
        };
    }

    async Task UpdateUserAuditingAndSecurity(ApplicationUser user, string ipAddress)
    {
        var auditing = await userAuditingRepository.GetByUserIdAsync(user.Id);
        var security = await userSecurityRepository.GetByFilterAsync(x => x.UserId == user.Id);
        if (security != null)
        {
            security.LastLoginDate = DateTime.UtcNow;
            security.IPAddress = ipAddress;
            security.Otp = "";
            security.LastOtpDate = null;
        }
        else
        {
            await userSecurityRepository.AddAsync(
                new UserSecurity
                {
                    UserId = user.Id,
                    IsActive = true,
                    LastLoginDate = DateTime.UtcNow,
                    Otp = "",
                    IPAddress = userContext.RemoteIp.Value,
                }
            );
        }

        await unitOfWork.SaveChangesAsync();
    }
}
