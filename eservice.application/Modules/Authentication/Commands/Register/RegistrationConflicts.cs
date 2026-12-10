using Core.Models.Auth;
using Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.Authentication.Commands.Login;

// The "already registered" rules, shared by registration and the live availability check so the
// two can never disagree.
internal static class RegistrationConflicts
{
    public static async Task<bool> NationalIdExistsAsync(
        ApplicationDBContext dbContext,
        UserManager<ApplicationUser> userManager,
        string nationalId,
        CancellationToken cancellationToken = default
    )
    {
        if (await dbContext.UserProfile.AsNoTracking().AnyAsync(p => p.NationalId == nationalId, cancellationToken))
            return true;

        // Also taken when the user exists and is verified
        var user = await userManager.FindByNameAsync(nationalId);
        return user != null && (user.Profile?.IsEmailVerified == true || user.Profile?.IsPhoneVerified == true);
    }

    // Email/phone must not belong to another account; the same national id is excluded
    // because re-registering an unverified user reuses their own contact info.
    public static async Task<bool> EmailExistsAsync(
        ApplicationDBContext dbContext,
        string email,
        string? nationalId,
        CancellationToken cancellationToken = default
    ) =>
        await dbContext
            .Users.AsNoTracking()
            .AnyAsync(u => u.Email == email && u.UserName != nationalId, cancellationToken)
        || await dbContext
            .UserProfile.AsNoTracking()
            .AnyAsync(p => p.Email == email && p.NationalId != nationalId, cancellationToken);

    public static async Task<bool> PhoneNumberExistsAsync(
        ApplicationDBContext dbContext,
        string phoneNumber,
        string? nationalId,
        CancellationToken cancellationToken = default
    ) =>
        await dbContext
            .Users.AsNoTracking()
            .AnyAsync(u => u.PhoneNumber == phoneNumber && u.UserName != nationalId, cancellationToken)
        || await dbContext
            .UserProfile.AsNoTracking()
            .AnyAsync(p => p.PhoneNumber == phoneNumber && p.NationalId != nationalId, cancellationToken);
}
