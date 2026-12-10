using System.Net;
using System.Security.Claims;
using AutoMapper;
using Core.Entities.Auth;
using Core.Entities.Setting;
using Core.Exceptions;
using core.FilterParamsModels.Login;
using Core.Models.Auth;
using Core.Models.Login;
using core.Models.Setting;
using core.Models.SharedModels;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Services.Constants;
using Services.Email;
using Services.Error;
using Services.Generic;
using services.Templates;
using static core.Enum.Enum;

namespace services.Modules.Admin.Login;

public class LoginProfileService(
    IGenericRepository<UserProfile> repository,
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    IMapper mapper,
    IGenericRepository<Privilege> privilegeRepository,
    IEmailService emailService,
    IGenericRepository<MailTemplate> mailTemplateRepositiory
)
    : GenericService<UserProfile, UserProfileModel, IGenericRepository<UserProfile>, UserProfileFilterParams>(
        repository,
        mapper
    ),
        ILoginUserProfileService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public override async Task<UserProfileModel> UpdateAsync(UserProfileModel dto)
    {
        var netUser =
            await _userManager.FindByIdAsync(dto.FkUserId)
            ?? throw new BusinessValidationException(ErrorMessages.UserNotFound);
        if (
            !string.IsNullOrWhiteSpace(dto.Email)
            && !string.Equals(netUser.Email, dto.Email, StringComparison.OrdinalIgnoreCase)
        )
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser is not null)
                throw new BusinessValidationExceptionWiithStatusCode("USER_EXIST", HttpStatusCode.NotFound);

            var setEmail = await _userManager.SetEmailAsync(netUser, dto.Email);
            await _userManager.SetUserNameAsync(netUser, dto.Email);
            if (!setEmail.Succeeded)
                throw new BusinessValidationException(string.Join(", ", setEmail.Errors.Select(e => e.Description)));
        }

        var privileges = await privilegeRepository.FindByConditionAsync(p => p.FkUserProfile == dto.Id);
        if (privileges.Any())
            privilegeRepository.RemoveRange(privileges);

        if (dto.Privileges is not null && dto.Privileges.Any())
            dto.Privileges = dto
                .Privileges.Select(p =>
                {
                    p.Id = 0;
                    return p;
                })
                .ToList();

        netUser.Auditing.RoleId = RoleConstants.RoleNameToId[RoleNames.Admin];
        netUser.IsActive = (bool)dto.IsActive;
        await _userManager.UpdateAsync(netUser);
        return await base.UpdateAsync(dto);
    }

    public string GetCurrentUserId()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirstValue("uid");
        //?? throw new UnauthorizedAccessException(ErrorMessages.Auth_AccessDenied);
    }

    public async Task<UserProfile> GetCurrentUserProfileAsync()
    {
        var userId = GetCurrentUserId();
        var profile =
            (
                await repository.GetWithIncludesAndConditionAsync(u => u.FkUserId == userId, u => u.Privileges)
            ).FirstOrDefault() ?? throw new BusinessValidationException(ErrorMessages.UserNotFound);
        return profile;
    }

    public async Task<ApplicationUser> AddNetUserAsync(string email, string password, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new BusinessValidationException("Email is required");

        if (string.IsNullOrWhiteSpace(password))
            throw new BusinessValidationException("Password is required");

        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
            throw new BusinessValidationException("User with this email already exists");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            IsActive = isActive,
        };

        var createResult = await _userManager.CreateAsync(user, password);
        //await emailService.Send(user.Email, "Password", PasswordGenerator.GetTemplateOfPassword(password));
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            throw new ExternalServiceException($"User creation failed: {errors}");
        }

        return user;
    }

    public override async Task<UserProfileModel> AddAsync(UserProfileModel dto)
    {
        var result = await base.AddAsync(dto);
        if (result is not null)
        {
            var template = _mapper.Map<MailTemplateModel>(
                (
                    await mailTemplateRepositiory.FindByConditionAsync(p =>
                        p.FkMessageTypeId == (int)MESSAGE_TYPE.SEND_PASSWORD
                    )
                ).FirstOrDefault()
            );

            template = configMailTemplate(template, dto);
            await emailService.Send(
                dto.Email,
                "Password",
                EmailTemplates.BuildDefaultEmailTemplate(template, dto.Password)
            );
        }

        return result;
    }

    private MailTemplateModel configMailTemplate(MailTemplateModel template, UserProfileModel profile)
    {
        template.Description = template.Description.Replace("@USER_NAME", profile.FullNameAr);
        template.DescriptionAr = template.DescriptionAr.Replace("@USER_NAME", profile.FullNameAr);
        return template;
    }
}
