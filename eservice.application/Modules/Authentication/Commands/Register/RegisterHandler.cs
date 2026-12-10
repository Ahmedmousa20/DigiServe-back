using AutoMapper;
using Core.Entities.Auth;
using Core.Exceptions;
using Core.Models.Auth;
using Core.Models.Auth.Register;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserAuditing;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using Services.JwtSetting;
using static core.Enum.Enum;

namespace services.Modules.Authentication.Commands.Login;

internal sealed class RegisterHandler(
    UserManager<ApplicationUser> _userManager,
    IUserProfileRepository userProfileRepository,
    IRoleRepository roleRepository,
    RoleManager<ApplicationRole> roleManager,
    IGenericRepository<Privilege> privilegeRepository,
    IUserAuditingRepository userAuditingRepository,
    IGenericRepository<UserSecurity> userSecurityRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IUserRepository userRepository,
    Lazy<ApplicationDBContext> dbContext,
    IUserContext userContext
) : IRequestHandler<RegisterCommand, AuthModel>
{
    private readonly Lazy<ApplicationDBContext> _dbContext = dbContext;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

    public async Task<AuthModel> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Value.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1️⃣ Validate: throws if user exists & verified
            await ValidateUserDoesNotExist(request.Model);

            // 2️⃣ Try to find existing user (possibly unverified)
            var existingUser = await _userManager.FindByNameAsync(request.Model.NationalId);

            ApplicationUser user;

            if (existingUser != null)
            {
                // 3️⃣ Update existing unverified user
                user = await UpdateExistingUnverifiedUserAsync(existingUser, request.Model, cancellationToken);
            }
            else
            {
                // 4️⃣ Create new user
                user = await CreateUserAsync(request.Model);

                // 5️⃣ Create related profile (after user.Id exists)
                await CreateUserProfileAsync(user, request.Model, cancellationToken);
            }

            // 6️⃣ Ensure "Applicant" role assigned
            await AssignRoleIfExistsAsync(user, "Applicant");

            // 7️⃣ Update auditing and security info
            await UpdateUserAuditingAndSecurity(user, userContext.RemoteIp.Value);

            // 8️⃣ Generate authentication cookies / tokens
            await GenerateAuthCookies(user);

            // 9️⃣ Commit transaction
            await transaction.CommitAsync(cancellationToken);

            // 🔟 Reload user with relations for response
            var userWithRelations =
                await _dbContext
                    .Value.Users.Include(u => u.Auditing)
                    .Include(u => u.Profile)
                    .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken)
                ?? throw new BusinessValidationException(ErrorMessages.UserNotFound);

            // 1️⃣1️⃣ Return authentication response
            return await GenerateAuthResponse(userWithRelations, userWithRelations.Profile);
        }
        catch (CustomException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new ExternalServiceException(ErrorMessages.Server_InternalError, ex);
        }
    }

    private async Task<ApplicationUser> UpdateExistingUnverifiedUserAsync(
        ApplicationUser existingUser,
        RegisterModel model,
        CancellationToken cancellationToken
    )
    {
        // Example: update mutable registration data
        existingUser.Email = model.Email;
        existingUser.PhoneNumber = model.PhoneNumber;
        existingUser.UserName = model.NationalId; // or keep as-is

        var profile = new UserProfile
        {
            FullNameAr = model.FullNameAr?.Trim() ?? string.Empty,
            FullNameEn = model.FullNameEn?.Trim(),
            NationalId = model.NationalId?.Trim() ?? string.Empty,
            Email = model.Email?.Trim() ?? string.Empty,
            PhoneNumber = model.PhoneNumber?.Trim() ?? string.Empty,
            FkGenderId = model.GenderID,
            FkCityId = model.CityId,
            RegionId = model.RegionId,
            EducationLevelId = model.EducationLevelId,
            NationalityId = model.NationalityId,
            BirthDate = model.BirthDate,
            IsActive = true,
            IsPhoneVerified = false,
            IsEmailVerified = false,
        };

        if (existingUser.Profile != null)
        {
            existingUser.Profile = profile;
        }
        _dbContext.Value.Users.Update(existingUser);
        await _dbContext.Value.SaveChangesAsync(cancellationToken);

        return existingUser;
    }

    // ✅ Fix: Ensure Id is always set before CreateAsync
    private async Task<ApplicationUser> CreateUserAsync(RegisterModel model)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = model.NationalId.Trim(),
            Email = model.Email?.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            IsActive = true,
            AuthenticationProvider = AuthenticationProvider.External,
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            // The client translates the message key, so it must be a bare key. Identity's own
            // descriptions go on the inner exception so they still reach the logs.
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BusinessValidationException(
                GetIdentityErrorKey(result.Errors),
                new InvalidOperationException(errors)
            );
        }

        return user;
    }

    // The user name is the national id, so user-name failures are reported against it.
    private static readonly Dictionary<string, string> IdentityErrorKeys = new()
    {
        [nameof(IdentityErrorDescriber.PasswordTooShort)] = ErrorMessages.PasswordMinLength,
        [nameof(IdentityErrorDescriber.PasswordRequiresDigit)] = ErrorMessages.PasswordRequiresDigit,
        [nameof(IdentityErrorDescriber.PasswordRequiresLower)] = ErrorMessages.PasswordRequiresLower,
        [nameof(IdentityErrorDescriber.PasswordRequiresUpper)] = ErrorMessages.PasswordRequiresUpper,
        [nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric)] =
            ErrorMessages.PasswordRequiresSpecialCharacter,
        [nameof(IdentityErrorDescriber.PasswordRequiresUniqueChars)] =
            ErrorMessages.PASSSWORD_VIOLATE_REGULAR_VALIDATION,
        [nameof(IdentityErrorDescriber.DuplicateUserName)] = ErrorMessages.UserNameAlreadyExists,
        [nameof(IdentityErrorDescriber.InvalidUserName)] = ErrorMessages.InvalidNationalId,
        [nameof(IdentityErrorDescriber.DuplicateEmail)] = ErrorMessages.EmailAlreadyExists,
        [nameof(IdentityErrorDescriber.InvalidEmail)] = ErrorMessages.EMAIL_NOT_VALID,
    };

    // The response carries a single message key, so the first recognised failure wins.
    private static string GetIdentityErrorKey(IEnumerable<IdentityError> errors)
    {
        foreach (var error in errors)
        {
            if (IdentityErrorKeys.TryGetValue(error.Code, out var key))
                return key;
        }

        return ErrorMessages.UserCreationFailed;
    }

    private async Task<UserProfile> CreateUserProfileAsync(
        ApplicationUser user,
        RegisterModel model,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrEmpty(user.Id))
            throw new BusinessValidationException(ErrorMessages.UserCreationFailed);

        var profile = new UserProfile
        {
            FkUserId = user.Id,
            FullNameAr = model.FullNameAr?.Trim() ?? string.Empty,
            FullNameEn = model.FullNameEn?.Trim(),
            NationalId = model.NationalId?.Trim() ?? string.Empty,
            Email = model.Email?.Trim() ?? string.Empty,
            PhoneNumber = model.PhoneNumber?.Trim() ?? string.Empty,
            FkGenderId = model.GenderID,
            FkCityId = model.CityId,
            RegionId = model.RegionId,
            EducationLevelId = model.EducationLevelId,
            NationalityId = model.NationalityId,
            BirthDate = model.BirthDate,
            IsActive = true,
            IsIndividual = true,
        };

        await _dbContext.Value.UserProfile.AddAsync(profile, cancellationToken);
        await _dbContext.Value.SaveChangesAsync(cancellationToken);

        return profile;
    }

    private async Task AssignRoleIfExistsAsync(ApplicationUser user, string roleName)
    {
        if (await _roleManager.RoleExistsAsync(roleName))
            await _userManager.AddToRoleAsync(user, roleName);
        else
            throw new BusinessValidationException(
                ErrorMessages.RegistrationRoleNotConfigured,
                new InvalidOperationException($"Role '{roleName}' does not exist.")
            );
    }

    // Checked here because the pipeline ValidationBehavior is a no-op.
    private async Task ValidateUserDoesNotExist(RegisterModel model)
    {
        var db = _dbContext.Value;

        if (await RegistrationConflicts.NationalIdExistsAsync(db, _userManager, model.NationalId))
            throw new ConflictException(ErrorMessages.UserNameAlreadyExists);

        var email = model.Email?.Trim();
        if (
            !string.IsNullOrWhiteSpace(email)
            && await RegistrationConflicts.EmailExistsAsync(db, email, model.NationalId)
        )
            throw new ConflictException(ErrorMessages.EmailAlreadyExists);

        var phone = model.PhoneNumber?.Trim();
        if (
            !string.IsNullOrWhiteSpace(phone)
            && await RegistrationConflicts.PhoneNumberExistsAsync(db, phone, model.NationalId)
        )
            throw new ConflictException(ErrorMessages.PHONE_ALREADY_EXIST);
    }

    private async Task GenerateAuthCookies(ApplicationUser user)
    {
        var accessToken = await tokenService.CreateAccessTokenAsync(user);
        var refreshJti = Guid.NewGuid().ToString();
        var refreshToken = await tokenService.CreateRefreshToken(refreshJti, user);
        var userToken = await tokenService.CreateUserDataTokenAsync(user);

        tokenService.SetAuthCookies(accessToken.ToString(), refreshToken, refreshJti, userToken);
    }

    private async Task<AuthModel> GenerateAuthResponse(ApplicationUser user, UserProfile? userProfile = null)
    {
        var jwtSecurityToken = await tokenService.CreateAccessTokenAsync(user, RoleNames.Applicant);
        var roleObj = await roleRepository.GetByIdAsyncForStringKeys(user.Auditing.RoleId);

        userProfile ??=
            await userProfileRepository.LoadUserProfileAsync(user.Id)
            ?? throw new BusinessValidationException(ErrorMessages.UserNotFound);

        var roleNames = await _userManager.GetRolesAsync(user);
        var roles = await roleRepository.GetRolesByNamesAsync(roleNames);

        return new AuthModel
        {
            Id = userProfile.Id,
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = userProfile.ProfilePhoto,
            RoleId = roleObj.Id,
            RoleName = roleObj.RoleName,
            RoleNameAr = roleObj.RoleNameAr,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = user.LockoutEnd,
            Privileges = [.. await privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == userProfile.Id)],
            Roles = [.. roles],
            IsPhoneVerified = userProfile.IsPhoneVerified,
            IsEmailVerified = userProfile.IsEmailVerified,
        };
    }

    private async Task UpdateUserAuditingAndSecurity(ApplicationUser user, string ipAddress)
    {
        var auditing = await userAuditingRepository.GetByUserIdAsync(user.Id);
        if (auditing == null)
        {
            var applicantRole = await _roleManager.FindByNameAsync("Applicant");
            auditing = new UserAuditing
            {
                UserId = user.Id,
                RoleId = applicantRole?.Id ?? string.Empty,
                UserUpdateVersion = Guid.NewGuid().ToString(),
            };

            await userAuditingRepository.AddAsync(auditing);
        }
        else
        {
            auditing.UserUpdateVersion = Guid.NewGuid().ToString();
        }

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
                    IPAddress = ipAddress,
                }
            );
        }

        await unitOfWork.SaveChangesAsync();
    }
}
