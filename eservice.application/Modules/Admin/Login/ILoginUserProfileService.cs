using Core.Entities.Auth;
using core.FilterParamsModels.Login;
using Core.Models.Auth;
using Core.Models.Login;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Admin.Login;

public interface ILoginUserProfileService
    : IGenericService<
        UserProfile,
        UserProfileModel,
        IGenericRepository<UserProfile>,
        UserProfileFilterParams
    >
{
    Task<UserProfile> GetCurrentUserProfileAsync();
    string GetCurrentUserId();
    Task<ApplicationUser> AddNetUserAsync(string email, string password, bool isActive = true);
}
