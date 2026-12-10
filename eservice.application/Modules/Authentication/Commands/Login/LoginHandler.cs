using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Auth;
using Core.Exceptions;
using core.Extensions;
using Core.Models.Auth;
using core.Models.Orders;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserAuditing;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Services.Error;
using Services.JwtSetting;
using static core.Enum.Enum;

namespace services.Modules.Authentication.Commands.Login;

internal sealed class LoginHandler(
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
    IUserRepository userRepository
) : IRequestHandler<LoginCommand, AuthModel>
{
    public async Task<AuthModel> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        //var user = await userRepository.GetByUsernameAsync(request.Model.UserName, cancellationToken);
        var user = await _userManager.FindByNameAsync(request.Model.UserName);

        if (user == null)
            throw new ForbiddenException("AUTH_INVALID_CREDENTIALS");

        var isValid = await _userManager.CheckPasswordAsync(user, request.Model.Password);

        if (!isValid)
            throw new AuthenticationException(ErrorMessages.UserNameOrPasswordInvalid);
        var userProfile = await userProfileRepository.LoadUserProfileForLoginAsync(user.Id, cancellationToken);
        AuthModel authModel = null;
        if (MustLoginDirectly(request, userProfile))
        {
            var linkedAccount = request.Model.LinkedAccountId.HasValue
                ? userProfile.LinkedAccounts.FirstOrDefault(x => x.Id == request.Model.LinkedAccountId.Value)
                : null;

            if (!request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Any())
            {
                // prefer the active (non-cancelled) account when logging in directly
                var activeLinkedAccounts = ActiveLinkedAccounts(userProfile);
                linkedAccount = activeLinkedAccounts.Any()
                    ? activeLinkedAccounts.First()
                    : userProfile.LinkedAccounts.First();
            }
            var company = linkedAccount?.Company;
            await UpdateUserAuditingAndSecurity(user, userContext.RemoteIp.Value);
            await GenerateAuthCookies(user, linkedAccount?.Id ?? 0, company?.Id ?? 0);
            authModel = await GenerateAuthResponse(user, userProfile);
            authModel = await SetLinkedAccounts(request, userProfile, authModel);
        }
        else if (MustReturnLinkedAccountsOnly(request, userProfile))
        {
            authModel = await SetLinkedAccounts(request, userProfile, authModel);
        }
        return authModel;
    }

    bool MustLoginDirectly(LoginCommand request, UserProfile userProfile) =>
        (userProfile.IsIndividual || userProfile.LinkedAccounts.Count <= 1)
        || (request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Count > 1)
        // more than one linked account but only a single non-cancelled one:
        // log in directly using that account
        || (!request.Model.LinkedAccountId.HasValue && ActiveLinkedAccounts(userProfile).Count == 1);

    // Linked accounts that are not cancelled.
    List<LinkedAccount> ActiveLinkedAccounts(UserProfile userProfile) =>
        userProfile.LinkedAccounts.Where(x => x.StatusId != (int)LinkedAccountStatus.CanceledAccount).ToList();

    bool MustReturnLinkedAccountsOnly(LoginCommand request, UserProfile userProfile) =>
        !request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Count > 1;

    async Task GenerateAuthCookies(ApplicationUser user, int? linkedAccountId = 0, int? companyId = 0)
    {
        var userMap = mapper.Map<ApplicationUser>(user);
        var linkId = linkedAccountId.HasValue ? linkedAccountId.Value : 0;
        var compId = companyId.HasValue ? companyId.Value : 0;
        var accessToken = await tokenService.CreateAccessTokenAsync(
            userMap,
            "EXTERNAL",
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

    async Task<AuthModel> GenerateAuthResponse(ApplicationUser user, UserProfile? userProfile = null)
    {
        var userMap = mapper.Map<ApplicationUser>(user);
        // prefer the active (non-cancelled) account so the response token matches the login account
        var linkedAccount =
            ActiveLinkedAccounts(userProfile).FirstOrDefault() ?? userProfile.LinkedAccounts.FirstOrDefault();
        var company = linkedAccount?.Company;
        var jwtSecurityToken = await tokenService.CreateAccessTokenAsync(
            userMap,
            "EXTERNAL",
            linkedAccount?.Id ?? 0,
            company?.Id ?? 0
        );
        var RoleObj = await roleRepository.GetByIdAsyncForStringKeys(user.Auditing?.RoleId ?? string.Empty);
        if (userProfile == null)
        {
            userProfile = await userProfileRepository.LoadUserProfileAsync(user.Id);

            if (userProfile == null)
            {
                throw new NotFoundException("AUTH_INVALID_CREDENTIALS");
            }
        }
        var roleNames = await _userManager.GetRolesAsync(user);

        var roles = await roleRepository.GetRolesByNamesAsync(roleNames);
        return new AuthModel
        {
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = userProfile.ProfilePhoto,
            RoleId = RoleObj?.Id ?? default,
            RoleName = RoleObj?.RoleName ?? default,
            RoleNameAr = RoleObj?.RoleNameAr ?? default,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = user.LockoutEnd,
            Email = userProfile.Email,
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

    async Task<AuthModel> SetLinkedAccounts(
        LoginCommand request,
        UserProfile userProfile,
        AuthModel currentAuthModel = null
    )
    {
        AuthModel authModel = currentAuthModel.HasValue() ? currentAuthModel : new();
        LinkedAccountModel currentLinkedAccount = null;

        if (!request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Count > 1)
        {
            authModel.LinkedAccounts = mapper.Map<List<LinkedAccountModel>>(userProfile.LinkedAccounts);

            userProfile.LinkedAccounts = userProfile
                .LinkedAccounts.Where(x => x.StatusId != (int)LinkedAccountStatus.CanceledAccount)
                .ToList();
            if (userProfile.LinkedAccounts.Count > 1)
            {
                authModel.LinkedAccounts = mapper.Map<List<LinkedAccountModel>>(userProfile.LinkedAccounts);
            }
            else
            {
                authModel.CurrentLinkedAccount = mapper.Map<LinkedAccountModel>(userProfile.LinkedAccounts.FirstOrDefault());
            }
        }
        else if (request.Model.LinkedAccountId.HasValue && userProfile.LinkedAccounts.Count > 1)
        {
            authModel.CurrentLinkedAccount = mapper.Map<LinkedAccountModel>(
                userProfile.LinkedAccounts.FirstOrDefault(x => x.Id == request.Model.LinkedAccountId.Value)
            );
            var otherLinkedAccounts = await linkedAccountRepository.LoadLinkedAccountExcludeSepcificLinkedAccountAsync(
                request.Model.LinkedAccountId.Value,
                userProfile.Id
            );
            authModel.LinkedAccounts.AddRange(mapper.Map<List<LinkedAccountModel>>(otherLinkedAccounts));
        }
        else if (userProfile.LinkedAccounts.Count == 1)
        {
            authModel.CurrentLinkedAccount = mapper.Map<LinkedAccountModel>(userProfile.LinkedAccounts.FirstOrDefault());
        }
        return authModel;
    }
}
