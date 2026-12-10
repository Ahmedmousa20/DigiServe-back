using System.Data;
using AutoMapper;
using Core.Entities.Auth;
using Core.Entities.Setting;
using Core.Exceptions;
using Core.Models.Auth;
using core.Models.Login;
using infra.Repository.Modules.Authentication.InternalUserProfile;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Email;
using Services.Password;
using static core.Enum.Enum;

namespace services.Modules.Authentication.Commands;

public sealed class AddInternalUserProfileHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IUserContext userContext,
    UserManager<ApplicationUser> userManager,
    IGenericRepository<MailTemplate> _mailTemplateRepositiory,
    IGenericRepository<UserProfile> _profileRepository,
    IGenericRepository<ApplicationUser> _userRepository,
    IEmailService _emailService,
    RoleManager<ApplicationRole> roleManager,
    IInternalUserProfileRepository internalUserProfileRepository,
    IMapper mapper,
    IMediator _mediator,
    ILookupRepository lookupRepository
) : IRequestHandler<AddInternalUserProfileCommand, InternalUserProfileModel>
{
    public async Task<InternalUserProfileModel> Handle(
        AddInternalUserProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        try
        {
            // 🔹 Generate password
            // var password = PasswordGenerator.Generate(8, 1);
            var password = Guid.NewGuid().ToString("N").Substring(0, 10) + "A1!";
            // 🔹 Create Identity User (NO PasswordHash HERE)
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = request.Model.NationalId,
                Email = request.Model.Email,
                IsActive = (bool)request.Model.IsActive,
                AuthenticationProvider = AuthenticationProvider.External,

                // optional safety (Identity will also set it)
                SecurityStamp = Guid.NewGuid().ToString(),
            };

            // 🔹 Create user in Identity
            var createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                throw new ExternalServiceException($"User creation failed: {errors}");
            }

            // 🔹 Reload user from store (IMPORTANT FIX)
            var persistedUser = await userManager.FindByIdAsync(user.Id);

            if (persistedUser == null)
                throw new ExternalServiceException("User was not found after creation");

            // 🔹 Load roles
            var roles = await roleManager
                .Roles.Where(r => request.Model.RolesToUser.Contains(r.Id))
                .ToListAsync(cancellationToken);

            var roleNames = roles.Select(r => r.Name).ToList();

            if (roleNames.Any(string.IsNullOrEmpty))
                throw new ExternalServiceException("One or more role names are invalid");

            // 🔹 Assign roles (USING PERSISTED USER)
            var roleResult = await userManager.AddToRolesAsync(persistedUser, roleNames);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new ExternalServiceException($"Add roles failed: {errors}");
            }

            // 🔹 Create Profile
            request.Model.FkUserId = user.Id;

            var profile = mapper.Map<UserProfile>(request.Model);

            // TEMPORARY FIX WILL BE REMOVED ACCORDING TO THE BUSINESS IN THIS CASE: Assign default education level
            var educationLevels = await lookupRepository.GetActiveLookupByLookUpTypeId((int)LookupType.EducationLevel);

            var educationLevel =
                educationLevels.FirstOrDefault(l => l.LookupAr != null && l.LookupAr.Contains("بكالوريوس"))
                ?? educationLevels.FirstOrDefault();

            profile.EducationLevelId = educationLevel?.Id;

            var profileResult = await _profileRepository.AddAsync(profile);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            // 🔹 Send Email
            await _emailService.Send(user.Email, password, PasswordGenerator.GetTemplateOfPassword(password));

            return request.Model;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
