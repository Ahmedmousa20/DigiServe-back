using System.Data;
using System.Net;
using System.Security.Claims;
using AutoMapper;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
using Core.Entities.Setting;
using Core.Exceptions;
using core.Models.Auth;
using Core.Models.Auth;
using Core.Models.Auth.Login;
using Core.Models.Auth.Nafath;
using Core.Models.Auth.Register;
using core.Models.Setting;
using core.Models.SharedModels;
using eservice.application.Common.Messages;
using eservice.application.Enum;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Services.Email;
using Services.Error;
using Services.Helper;
using Services.JwtSetting;
using Services.Password;
using services.Templates;
using static Core.Enum.AuthEnums;
using static core.Enum.Enum;
using static Core.Enum.MessageEnums;

namespace Services.Authentication.AdminAuth;

public class ExternalAuthService(
    IHttpContextAccessor httpContextAccessor,
    ApplicationDBContext context,
    UserManager<ApplicationUser> userManager,
    IMapper mapper,
    ApplicationDBContext dbContext,
    RoleManager<ApplicationRole> roleManager,
    SignInManager<ApplicationUser> signInManager,
    IGenericRepository<UserProfile> profileRepository,
    HttpClient httpClient,
    IConfiguration configuration,
    IEmailService emailService,
    IGenericRepository<Message> messageRepository,
    IOptions<JWT> jwt,
    ITokenService tokenService,
    IGenericRepository<ApplicationUser> userRepository,
    IGenericRepository<Privilege> privilegeRepository,
    IGenericRepository<MailTemplate> mailTemplateRepositiory,
    IUnitOfWork unitOfWork
) : IexternalAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDBContext _dbContext = dbContext;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
    private readonly IGenericRepository<UserProfile> _profileRepository = profileRepository;
    private readonly HttpClient _httpClient = httpClient;
    private readonly IConfiguration _configuration = configuration;
    private readonly IEmailService _emailService = emailService;
    private readonly IGenericRepository<Message> _messageRepository = messageRepository;
    private readonly JWT _jwt = jwt.Value;
    private readonly ITokenService _tokenService = tokenService;
    private readonly IGenericRepository<ApplicationUser> _userRepository = userRepository;
    private readonly IGenericRepository<Privilege> _privilegeRepository = privilegeRepository;
    private readonly IGenericRepository<MailTemplate> _mailTemplateRepositiory = mailTemplateRepositiory;
    private readonly ApplicationDBContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task SetUserLogoutTimeAsync()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue("uid");
        if (!string.IsNullOrEmpty(userId))
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                // Use local server time, or DateTime.UtcNow if you prefer UTC
                user.LockoutEnd = DateTime.Now;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
        }
    }

    public async Task<AuthModel> RegisterAsync(RegisterModel model)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();

        await ValidateUserDoesNotExist(model);
        var user = await CreateUserAsync(model);

        // إضافة role افتراضي مثلاً "User"
        if (await _roleManager.RoleExistsAsync(RoleNames.Applicant))
            await _userManager.AddToRoleAsync(user, RoleNames.Applicant);

        var authResponse = await GenerateAuthResponse(user, user.Profile);
        await transaction.CommitAsync();
        return authResponse;
    }

    private async Task<ApplicationUser> CreateUserAsync(RegisterModel model)
    {
        var user = new ApplicationUser
        {
            UserName = model.NationalId.Trim(),
            Profile = new UserProfile
            {
                NationalId = model.NationalId.Trim(),
                FkGenderId = model.GenderID,
                FkCityId = model.CityId,
                RegionId = model.RegionId,
            },
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            // var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BusinessValidationException(ErrorMessages.UserCreationFailed);
        }

        return user;
    }

    public async Task<AuthModel> LoginAsync(LoginModel model)
    {
        if (string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.Password))
            throw new AuthenticationException(ErrorMessages.UserNameOrPasswordInvalid);

        // 1. Find user
        var user = await _userManager.FindByNameAsync(model.UserName);
        if (user == null)
            throw new AuthenticationException(ErrorMessages.UserNameOrPasswordInvalid);

        // 2. Verify password
        var isAuthenticated = await _signInManager.UserManager.CheckPasswordAsync(user, model.Password);
        if (!isAuthenticated)
            throw new AuthenticationException(ErrorMessages.UserNameOrPasswordInvalid);

        // 3. Load profile safely
        var userProfile = await _dbContext.UserProfile.FirstOrDefaultAsync(p => p.FkUserId == user.Id);
        if (userProfile == null)
            throw new ForbiddenException("User profile not found");

        // 4. Active checks
        if (user.IsActive == false)
            throw new ForbiddenException(ErrorMessages.UserNotActive);

        if (userProfile.IsActive == false)
            throw new ForbiddenException(ErrorMessages.UserNotActive);
        await UpdateUserAuditingAndSecurity(
            user,
            _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress.ToString()
        );

        // 5. Cookies + Auth response
        await GenerateAuthCookies(user);
        return await GenerateAuthResponse(user);
    }

    private async Task UpdateUserAuditingAndSecurity(ApplicationUser user, string ipAddress)
    {
        // Auditing
        var auditing = await _dbContext.UserAuditings.FirstOrDefaultAsync(a => a.UserId == user.Id);
        if (auditing != null)
        {
            auditing.UserUpdateVersion = "v" + DateTime.UtcNow.Ticks;
        }

        // Security
        var security = await _dbContext.UserSecurities.FirstOrDefaultAsync(s => s.UserId == user.Id);
        if (security != null)
        {
            security.LastLoginDate = DateTime.UtcNow;
            security.IPAddress = ipAddress;
            security.Otp = "";
            security.LastOtpDate = null;
        }
        else
        {
            // Optional: create new security record if missing

            _dbContext.UserSecurities.Add(
                new UserSecurity
                {
                    UserId = user.Id,
                    IsActive = true,
                    LastLoginDate = DateTime.UtcNow,
                    Otp = "",
                    IPAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress.ToString(),
                }
            );
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task<AuthModel> LoginAsyncbyOTP(LoginModel model)
    {
        var adminRoleId = await GetAdminRoleId();
        var user = _userManager.Users.SingleOrDefault(p =>
            p.UserName == model.UserName && p.Auditing.RoleId == adminRoleId
        );
        //// validate
        if (user is null)
            return new AuthModel
            {
                Message = ErrorMessage.Error_UserNameOrPassword_Message,
                MessageCode = ErrorMessage.Error_UserNameOrPassword_Code,
            };

        var profile = (await _profileRepository.FindByConditionAsync(p => p.FkUserId == user.Id)).FirstOrDefault();
        var Authenticated = await _signInManager.UserManager.CheckPasswordAsync(user, model.Password);

        if (!Authenticated)
        {
            return new AuthModel
            {
                Message = ErrorMessage.Error_UserNameOrPassword_Message,
                MessageCode = ErrorMessage.Error_UserNameOrPassword_Code,
            };
        }
        else
        {
            if (user.IsActive != true)
            {
                return new AuthModel
                {
                    Message = ErrorMessage.Error_UserNotActive_Message,
                    MessageCode = ErrorMessage.Error_UserNotActive_Code,
                };
            }
        }

        var otp = OTP.Generate();
        user.Security.Otp = otp;
        user.Security.LastOtpDate = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        var message = "رمز التحقق : " + otp + "\nللدخول على المنصة ";
        //await _sMSService.SendAsync(profile.PhoneNumber, message);
        var maskedPhoneNumber = profile.PhoneNumber.Substring(profile.PhoneNumber.Length - 3);
        return new AuthModel
        {
            Message = "",
            MessageCode = 200,
            PhoneNumber = maskedPhoneNumber,
        };
    }

    /// <summary>
    ///  TODO: removing this fuction
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<AuthModel> ConfirmOtpAsync(ResetPasswordModel model)
    {
        var user = _userManager.Users.SingleOrDefault(p => p.Email == model.Email && p.Security.Otp == model.Otp);
        //// validate
        if (user is null)
            return new AuthModel
            {
                Message = ErrorMessage.Error_WrongOtp_Message,
                MessageCode = ErrorMessage.Error_WrongOtp_Code,
            };
        var dif = DateTime.UtcNow.Subtract((DateTime)user.Security.LastOtpDate).TotalSeconds;
        if (dif > Convert.ToInt32(_configuration["OTP:EXPIRATION_IN_SECONDS"]))
        {
            return new AuthModel
            {
                Message = ErrorMessage.Error_OtpExpired_Message,
                MessageCode = ErrorMessage.Error_OtpExpired_Code,
            };
        }

        // authentication successful
        var userMap = _mapper.Map<ApplicationUser>(user);
        var jwtSecurityToken = await _tokenService.CreateAccessTokenAsync(userMap, "EXTERNAL");
        //var RoleObj = _dbContext.Roles.Where(r => r.Id == userMap.RoleId).FirstOrDefault();
        var RoleObj = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == user.Auditing.RoleId);
        var Id = userMap.Id;
        var userProfile = _dbContext.UserProfile.Where(p => p.FkUserId == user.Id).FirstOrDefault();
        var profileId = userProfile?.Id;
        var defaultactions = new List<int>();
        if (profileId is not null)
        {
            defaultactions = _dbContext
                .ProfileDefaultActions.Where(i => i.FkUserProfileId == profileId)
                .Select(i => i.FkDefaultActionId)
                .ToList();
        }

        return new AuthModel
        {
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = userProfile.ProfilePhoto,
            RoleId = RoleObj.Id,
            RoleName = RoleObj.Name,
            RoleNameAr = RoleObj.RoleNameAr,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = user.LockoutEnd,
            Privileges = (
                await _privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == userProfile.Id)
            ).ToList(),
        };
    }

    public async Task<AuthModel> LoginByNafathAsync(string AuthCode)
    {
        var result = await _httpClient.GetAsync(_configuration["Nafath:GetClaimsNafathUrl"] + AuthCode);
        if (result.StatusCode == HttpStatusCode.OK)
        {
            var response = await result.Content.ReadAsStringAsync();
            var nafathCredentialsModel = JsonConvert.DeserializeObject<NafthResponseModel>(response);
            return await LoginByNafathUsingResponseModel(nafathCredentialsModel);
        }
        return default;
    }

    public async Task<int> ForgetPassword(string nid)
    {
        var adminRoleId = await GetAdminRoleId();
        var user = _userManager.Users.SingleOrDefault(p => p.UserName == nid && p.Auditing.RoleId == adminRoleId);
        if (user is null)
            return ErrorMessage.Error_ForgetPasswordNotFound_Code;

        var substraction = DateTime
            .Now.Subtract(
                user.Security.ForgetPasswordDate is not null ? (DateTime)user.Security.ForgetPasswordDate : DateTime.Now
            )
            .TotalMinutes;
        var differnceMinutes = (int)substraction;
        if (user.Security.ForgetPasswordDate is null || differnceMinutes > (int)ForgetPasswordEnum.TimeLimit)
        {
            user.Security.ForgetPasswordDate = DateTime.Now;
            user.Security.ForgetPasswordCount = 1;
        }
        else if (
            differnceMinutes < (int)ForgetPasswordEnum.TimeLimit
            && user.Security.ForgetPasswordCount < (int)ForgetPasswordEnum.CountLimit
        )
        {
            user.Security.ForgetPasswordCount++;
        }
        else if (
            differnceMinutes < (int)ForgetPasswordEnum.TimeLimit
            && user.Security.ForgetPasswordCount >= (int)ForgetPasswordEnum.CountLimit
        )
        {
            return ErrorMessage.Error_ForgetPasswordTimeLimit_Code;
        }
        var newPassword = PasswordGenerator.Generate(10, 1);
        user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, newPassword);

        var result = await _userManager.UpdateAsync(user);
        var PhoneNumber = await _dbContext
            .UserProfile.Where(p => p.FkUserId == user.Id)
            .Select(p => p.PhoneNumber)
            .FirstOrDefaultAsync();
        if (result.Succeeded)
        {
            var messageModel = (
                await _messageRepository.FindByConditionAsync(o => o.Id == (int)MessagesEnum.ForgetPasswordMessageId)
            )?.FirstOrDefault();
            var smsSent = false;
            var emailSent = false;
            if (messageModel is not null)
            {
                var d_Url = _configuration["Email:URL"];
                var maskedNID = "*******" + user.UserName.Substring(7);
                messageModel.SmsText = messageModel.SmsText.Replace("@maskednid", maskedNID);
                messageModel.SmsText = messageModel.SmsText.Replace("@newPassword", newPassword);

                messageModel.EmailText = messageModel.EmailText.Replace("@maskednid", maskedNID);
                messageModel.EmailText = messageModel.EmailText.Replace(
                    "@newPassword",
                    PasswordGenerator.GetTemplateOfPassword(newPassword)
                );

                // smsSent = await _sMSService.SMS(PhoneNumber, messageModel.SmsText);
                emailSent = await _emailService.Send(user.Email, messageModel.MessageType, messageModel.EmailText);
            }
        }

        return 1;
    }

    private async Task<AuthModel> LoginByNafathUsingResponseModel(NafthResponseModel model)
    {
        var adminRoleId = await GetAdminRoleId();
        var user = _userManager.Users.SingleOrDefault(p =>
            p.UserName == model.userid && p.Auditing.RoleId == adminRoleId
        );
        // validate
        if (user is null)
            return new AuthModel
            {
                Message = ErrorMessage.Error_UserNameOrPassword_Message,
                MessageCode = ErrorMessage.Error_UserNameOrPassword_Code,
            };

        // authentication successful
        var userMap = _mapper.Map<ApplicationUser>(user);
        var jwtSecurityToken = await _tokenService.CreateAccessTokenAsync(userMap, "EXTERNAL");
        var RoleObj = _dbContext.Roles.Where(r => r.Id == userMap.Auditing.RoleId).FirstOrDefault();
        var Id = userMap.Id;
        var userProfile = _dbContext.UserProfile.Where(p => p.FkUserId == user.Id).FirstOrDefault();
        var profileId = userProfile?.Id;
        var defaultactions = new List<int>();
        if (profileId is not null)
        {
            defaultactions = _dbContext
                .ProfileDefaultActions.Where(i => i.FkUserProfileId == profileId)
                .Select(i => i.FkDefaultActionId)
                .ToList();
        }
        return new AuthModel
        {
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = userProfile.ProfilePhoto,
            RoleId = RoleObj.Id,
            RoleName = RoleObj.Name,
            RoleNameAr = RoleObj.RoleNameAr,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = user.LockoutEnd,
            Privileges = (
                await _privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == userProfile.Id)
            ).ToList(),
        };
    }

    private async Task<string> GetAdminRoleId()
    {
        var result = await _roleManager
            .Roles.Where(r => r.RoleKey == (int)ApplicationRoleEnum.SystemAdministrator)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();
        return result;
    }

    private async Task<AuthModel> GenerateAuthResponse(ApplicationUser user, UserProfile? userProfile = null)
    {
        var userMap = _mapper.Map<ApplicationUser>(user);
        var jwtSecurityToken = await _tokenService.CreateAccessTokenAsync(userMap, "EXTERNAL");
        var RoleObj = _dbContext.Roles.Where(r => r.Id == user.Auditing.RoleId).FirstOrDefault();
        // Get user profile if not provided
        if (userProfile == null)
        {
            userProfile = await _dbContext.UserProfile.FirstOrDefaultAsync(p => p.FkUserId == user.Id);

            if (userProfile == null)
            {
                throw new NotFoundException("User profile not found");
            }
        }
        //var roleNames22 = await _userManager.roe(user);
        var roleIds = await _dbContext
            .UserRoles.Where(ur => ur.UserId == user.Id)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        var roleNames = await _dbContext
            .Roles.Where(r => roleIds.Contains(r.Id))
            .Select(r => new AuthRole
            {
                Id = r.Id,
                RoleName = r.RoleName,
                RoleNameAr = r.RoleNameAr,
            })
            .ToListAsync();
        return new AuthModel
        {
            IsAuthenticated = true,
            FullNameAr = userProfile.FullNameAr,
            FullName = userProfile.FullNameEn,
            ProfilePhoto = userProfile.ProfilePhoto,
            RoleId = RoleObj.Id,
            RoleName = RoleObj.RoleName,
            RoleNameAr = RoleObj.RoleNameAr,
            PhoneNumber = userProfile.PhoneNumber,
            MessageCode = 200,
            token = jwtSecurityToken,
            LockoutEnd = user.LockoutEnd,
            Privileges = (
                await _privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == userProfile.Id)
            ).ToList(),
            Roles = roleNames,
        };
    }

    private async Task GenerateAuthCookies(ApplicationUser user)
    {
        var userMap = _mapper.Map<ApplicationUser>(user);
        var accessToken = await _tokenService.CreateAccessTokenAsync(userMap, "EXTERNAL");
        var refreshJti = Guid.NewGuid().ToString();
        var refreshToken = await _tokenService.CreateRefreshToken(refreshJti, userMap);
        var userToken = await _tokenService.CreateUserDataTokenAsync(userMap);

        _tokenService.SetAuthCookies(accessToken.ToString(), refreshToken, refreshJti, userToken);
    }

    public async Task GenerateOtpForChangePasswordAsync(OtpSendRequest req)
    {
        var user = (await _userRepository.FindByConditionAsync(u => u.Email == req.Email)).FirstOrDefault();
        if (user is null)
            throw new AuthenticationException(ErrorMessages.UserNotFound);

        using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.Snapshot);
        try
        {
            user.Security.Otp = OTP.Generate();
            _userRepository.Update(user);
            var profile = (await _profileRepository.FindByConditionAsync(p => p.FkUserId == user.Id)).FirstOrDefault();
            var template = _mapper.Map<MailTemplateModel>(
                (
                    await _mailTemplateRepositiory.FindByConditionAsync(p =>
                        p.FkMessageTypeId == (int)MESSAGE_TYPE.CHANGE_PASSWORD
                    )
                ).FirstOrDefault()
            );

            template = configMailTemplate(template, profile);
            await _emailService.Send(
                user.Email,
                "Otp",
                EmailTemplates.BuildDefaultEmailTemplate(template, user.Security.Otp)
            );

            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            var exs = ex.Message;
            await transaction.RollbackAsync();
        }
    }

    public async Task<object> ConfirmChangePasswordOtpAsync(ResetPasswordModel model)
    {
        var user = (
            await _userRepository.FindByConditionAsync(u => u.Email == model.Email && u.Security.Otp == model.Otp)
        ).FirstOrDefault();
        //// validate
        if (user is null)
            return false;

        return true;
    }

    private async Task ValidateUserDoesNotExist(RegisterModel model)
    {
        if (await IsUserExistsAsync(model.NationalId))
        {
            throw new ConflictException(ErrorMessages.UserNameAlreadyExists);
        }
    }

    public async Task<bool> IsUserExistsAsync(string nationalId)
    {
        var user = await _userManager.FindByNameAsync(nationalId);
        return user != null;
    }

    private MailTemplateModel configMailTemplate(MailTemplateModel template, UserProfile profile)
    {
        template.Description = template.Description.Replace("@USER_NAME", profile.FullNameEn);
        template.DescriptionAr = template.DescriptionAr.Replace("@USER_NAME", profile.FullNameAr);
        return template;
    }
}
