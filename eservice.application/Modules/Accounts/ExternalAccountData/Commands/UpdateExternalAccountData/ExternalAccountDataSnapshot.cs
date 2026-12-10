using Core.Entities.Auth;

namespace services.Modules.Accounts.ExternalAccountData.Commands.UpdateExternalAccountData;

// Flat picture of everything the staff update can touch; stored as the audit before/after JSON.
internal sealed record ExternalAccountDataSnapshot
{
    public string NationalId { get; init; }
    public string FullNameAr { get; init; }
    public string? FullNameEn { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Email { get; init; }
    public int? NationalityId { get; init; }
    public bool IsPhoneVerified { get; init; }
    public bool IsEmailVerified { get; init; }
    public string? UserName { get; init; }
    public string? LoginEmail { get; init; }
    public string? LoginPhoneNumber { get; init; }
    public List<LinkedAccountContactSnapshot> LinkedAccounts { get; init; } = [];

    public static ExternalAccountDataSnapshot From(UserProfile profile) =>
        new()
        {
            NationalId = profile.NationalId,
            FullNameAr = profile.FullNameAr,
            FullNameEn = profile.FullNameEn,
            PhoneNumber = profile.PhoneNumber,
            Email = profile.Email,
            NationalityId = profile.NationalityId,
            IsPhoneVerified = profile.IsPhoneVerified,
            IsEmailVerified = profile.IsEmailVerified,
            UserName = profile.User.UserName,
            LoginEmail = profile.User.Email,
            LoginPhoneNumber = profile.User.PhoneNumber,
            LinkedAccounts = (profile.LinkedAccounts ?? [])
                .OrderBy(x => x.Id)
                .Select(x => new LinkedAccountContactSnapshot(
                    x.Id,
                    x.RequestNumber,
                    x.Name,
                    x.NameAr,
                    x.PhoneNumber,
                    x.Email
                ))
                .ToList(),
        };
}

internal sealed record LinkedAccountContactSnapshot(
    int Id,
    string RequestNumber,
    string Name,
    string NameAr,
    string PhoneNumber,
    string Email
);
