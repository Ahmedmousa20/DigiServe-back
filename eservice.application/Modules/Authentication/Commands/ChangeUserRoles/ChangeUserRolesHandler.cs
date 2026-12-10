//using System.Data;
using Core.Exceptions;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.User;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Error;

//using Microsoft.EntityFrameworkCore;

namespace services.Modules.Authentication.Commands.ChangeUserRoles;

public sealed class ChangeUserRolesHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager
) : IRequestHandler<ChangeUserRolesCommand, bool>
{
    public async Task<bool> Handle(ChangeUserRolesCommand request, CancellationToken cancellationToken)
    {
        // E-mail is not unique across accounts - GetByEmailAsync returns whichever row comes first,
        // so keying off it silently moved the roles onto a different user. Prefer the identity id.
        ApplicationUser? user = string.IsNullOrWhiteSpace(request.Model.FkUserId)
            ? await userRepository.GetByEmailAsync(request.Model.Email, cancellationToken)
            : await userManager.FindByIdAsync(request.Model.FkUserId);

        if (user is null)
            throw new NotFoundException("UserNotFound");

        List<ApplicationRole> roles = await roleManager
            .Roles.Where(r => request.Model.RolesToUser.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var currentRoleNames = await userManager.GetRolesAsync(user);
        var targetRoleNames = roles.Select(r => r.Name).ToList();

        var rolesToAddNames = targetRoleNames.Except(currentRoleNames).ToList();
        var rolesToRemoveNames = currentRoleNames.Except(targetRoleNames).ToList();

        // An id that matches no role, or one whose Identity Name is not set, silently drops out of
        // `roles` above and would leave the caller thinking the change went through.
        if (roles.Count != request.Model.RolesToUser.Distinct().Count() || targetRoleNames.Any(string.IsNullOrWhiteSpace))
            throw new BusinessValidationException(ErrorMessages.InvalidRoles);

        if (rolesToAddNames.Any())
        {
            IdentityResult addRolesResult = await userManager.AddToRolesAsync(user, rolesToAddNames);
            if (!addRolesResult.Succeeded)
            {
                throw new BusinessValidationException(
                    string.Join("; ", addRolesResult.Errors.Select(e => e.Description))
                );
            }
        }

        if (rolesToRemoveNames.Any())
        {
            IdentityResult removeRolesResult = await userManager.RemoveFromRolesAsync(user, rolesToRemoveNames);
            if (!removeRolesResult.Succeeded)
            {
                throw new BusinessValidationException(
                    string.Join("; ", removeRolesResult.Errors.Select(e => e.Description))
                );
            }
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
