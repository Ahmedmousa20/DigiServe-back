using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Auth;
using core.Extensions;
using core.Models.Auth;
using Core.Models.Auth;
using core.Models.Orders;
using Core.SharedModels.Response;
using eservice.integration.Nafath;
using infra.Repository.Modules.Authentication.NafathCredentials;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserAuditing;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using services.Hubs.NafathAuth;
using Services.JwtSetting;

namespace services.Modules.Authentication.Commands.LoginViaNafath;

internal sealed class LoginViaNafathLoginHandler(
    IMediator mediator,
    UserManager<ApplicationUser> _userManager,
    SignInManager<ApplicationUser> _signInManager,
    RoleManager<ApplicationRole> roleManager,
    IUserProfileRepository userProfileRepository,
    IRoleRepository roleRepository,
    IGenericRepository<Privilege> privilegeRepository,
    IUserAuditingRepository userAuditingRepository,
    IGenericRepository<UserSecurity> userSecurityRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IUserContext userContext,
    IUserRepository userRepository,
    IHubContext<NafathAuthHub, INafathAuthHub> nafathHubContext,
    INafathCredentialRepository nafathCredentialRepository
) : IRequestHandler<LoginViaNafathCommand, ApiResponse<AuthModel>>
{
    public async Task<ApiResponse<AuthModel>> Handle(LoginViaNafathCommand request, CancellationToken cancellationToken)
    {
        var nafathTransaction = await nafathCredentialRepository.FindByConditionAsync(
            x =>
                x.TransactionId
                == (
                    request.Model.TransactionId.HasValue()
                        ? request.Model.TransactionId
                        : NafathHalper.GetNafathTransactionIdFromToken(request.Model.Token)
                ),
            cancellationToken
        );
        var userProfile = await userProfileRepository.GetUserProfileByNationalIdAsync(
            nafathTransaction.NationalId,
            cancellationToken
        );

        var userRoles = (await userRepository.GetUserWithRolesByIdAsync(userProfile.User.Id, cancellationToken)).Roles;

        LinkedAccount currentLinkedAccount = null;

        if (!request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Count > 1)
        {
            var authModel_ = new AuthModel()
            {
                IsAuthenticated = false,
                LinkedAccounts = mapper.Map<List<LinkedAccountModel>>(userProfile.LinkedAccounts),
            };

            await nafathHubContext
                .Clients.Group(NafathAuthHub.GetGroupName(nafathTransaction.TransactionId))
                .FetchCredential(authModel_);

            return new ApiResponse<AuthModel>() { Data = authModel_ };
        }
        else if (request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Count > 1)
        {
            currentLinkedAccount = userProfile.LinkedAccounts.FirstOrDefault(la =>
                la.Id == request.Model.LinkedAccountId.Value
            );
        }
        else
            currentLinkedAccount = userProfile.LinkedAccounts.FirstOrDefault();

        await UpdateUserAuditingAndSecurityAsync(userProfile.User, userContext.RemoteIp.Value);
        await GenerateAuthCookiesAsync(userProfile.User, currentLinkedAccount);
        var authModel = await GenerateAuthResponseAsync(userProfile, currentLinkedAccount, userRoles, request);

        if (!request.Model.Token.HasValue())
            await nafathHubContext
                .Clients.Group(NafathAuthHub.GetGroupName(nafathTransaction.TransactionId))
                .FetchCredential(authModel);
        else
            await nafathHubContext
                .Clients.Group(NafathAuthHub.GetGroupName(nafathTransaction.TransactionId))
                .NafathLoginSuccessfullyAndNeedFetchCredential();

        return new ApiResponse<AuthModel>() { Data = authModel };
    }

    async Task<AuthModel> GenerateAuthResponseAsync(
        UserProfile userProfile,
        LinkedAccount currentLinkedAccount,
        List<ApplicationRole> userRoles,
        LoginViaNafathCommand command
    )
    {
        var linkId = currentLinkedAccount.Id;
        var compId = currentLinkedAccount.Company?.Id ?? 0;
        var jwtSecurityToken = await tokenService.CreateAccessTokenAsync(userProfile.User, "EXTERNAL", linkId, compId);
        var roleObj = await roleRepository.GetByIdAsyncForStringKeys(userProfile.User.Auditing?.RoleId ?? string.Empty);
        return new AuthModel
        {
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = userProfile.ProfilePhoto,
            RoleId = roleObj?.Id ?? default,
            RoleName = roleObj?.RoleName ?? default,
            RoleNameAr = roleObj?.RoleNameAr ?? default,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = userProfile.User.LockoutEnd,
            Privileges = (
                await privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == userProfile.Id)
            ).ToList(),
            Roles = userRoles
                .Select(x => new AuthRole()
                {
                    Id = x.Id,
                    RoleName = x.RoleName,
                    RoleNameAr = x.RoleNameAr,
                })
                .ToList(),
            LinkedAccounts = mapper.Map<List<LinkedAccountModel>>(
                userProfile.LinkedAccounts.Where(x => x.Id != currentLinkedAccount.Id)
            ),
            CurrentLinkedAccount = mapper.Map<LinkedAccountModel>(currentLinkedAccount),
        };
    }

    async Task UpdateUserAuditingAndSecurityAsync(ApplicationUser user, string ipAddress)
    {
        var auditing = user.Auditing;
        var security = user.Security;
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
    }

    async Task GenerateAuthCookiesAsync(ApplicationUser user, LinkedAccount currentLinkedAccount)
    {
        var linkId = currentLinkedAccount.Id;
        var compId = currentLinkedAccount.Company?.Id ?? 0;
        var accessToken = await tokenService.CreateAccessTokenAsync(
            user,
            "EXTERNAL",
            linkedAccount: linkId,
            companyId: compId
        );

        var refreshJti = Guid.NewGuid().ToString();
        var refreshToken = await tokenService.CreateRefreshToken(
            refreshJti,
            user,
            currentLinkedAccountId: linkId,
            currentCompanyId: compId
        );
        var userToken = await tokenService.CreateUserDataTokenAsync(user, linkedAccount: linkId, companyId: compId);
        tokenService.SetAuthCookies(accessToken.ToString(), refreshToken, refreshJti, userToken);
    }
}
