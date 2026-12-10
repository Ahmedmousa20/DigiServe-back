using System.Data;
using Core.Entities.Auth;
using Core.Exceptions;
using core.Extensions;
using core.Models.Accounts.ExternalAccountData;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.UserProfile;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using services.Common.Audit;
using Services.Error;

namespace services.Modules.Accounts.ExternalAccountData.Commands.UpdateExternalAccountData;

internal sealed class UpdateExternalAccountDataHandler(
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    UserManager<ApplicationUser> userManager,
    IAuditLogService auditLogService
) : IRequestHandler<UpdateExternalAccountDataCommand, ExternalAccountDataModel>
{
    public const string AuditEntityType = "UserProfile";
    public const string AuditAction = "EXTERNAL_ACCOUNT_DATA_UPDATED";
    public const string AuditModule = "Accounts";

    public async Task<ExternalAccountDataModel> Handle(
        UpdateExternalAccountDataCommand request,
        CancellationToken cancellationToken
    )
    {
        // Validated here, not in a FluentValidation validator: the MediatR ValidationBehavior is a no-op.
        var model = Normalize(request.Model);
        Validate(model);

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var profile = await userProfileRepository.GetForAccountDataUpdateAsync(model.Id, cancellationToken);
        if (profile?.User is null)
            throw new NotFoundException(ErrorMessages.UserNotFound);

        var user = profile.User;

        if (!await userProfileRepository.IsApplicantOnlyAsync(user.Id, cancellationToken))
            throw new BusinessValidationException(ErrorMessages.ACCOUNT_DATA_TARGET_NOT_EXTERNAL_USER);

        await EnsureNotUsedByAnotherUserAsync(model, profile, cancellationToken);

        if (
            model.NationalityId != profile.NationalityId
            && !await userProfileRepository.NationalityExistsAsync(model.NationalityId, cancellationToken)
        )
            throw new BusinessValidationException(ErrorMessages.NATIONALITY_NOT_EXIST);

        var before = ExternalAccountDataSnapshot.From(profile);

        SyncLinkedAccounts(profile, model);
        UpdateProfile(profile, model);
        UpdateLogin(user, model);

        var logged = await auditLogService.LogAsync(
            new AuditLogRequest<ExternalAccountDataSnapshot>(
                AuditEntityType,
                profile.Id.ToString(),
                AuditAction,
                before,
                ExternalAccountDataSnapshot.From(profile)
            )
            {
                Module = AuditModule,
                ReferenceNumber = before.NationalId,
                AttachmentDocId = model.AttachmentDocId,
            },
            cancellationToken
        );

        if (!logged)
            throw new BusinessValidationException(ErrorMessages.NO_CHANGES_DETECTED);

        // One save: the profile, login, linked accounts and the audit row commit together.
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await userProfileRepository.GetExternalAccountDataByIdAsync(profile.Id, cancellationToken);
    }

    private static UpdateExternalAccountDataModel Normalize(UpdateExternalAccountDataModel model) =>
        new()
        {
            Id = model.Id,
            UserName = model.UserName?.Trim() ?? string.Empty,
            NationalId = model.NationalId?.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            Email = model.Email?.Trim(),
            FullNameAr = model.FullNameAr?.Trim(),
            FullNameEn = model.FullNameEn.HasValue() ? model.FullNameEn.Trim() : null,
            NationalityId = model.NationalityId,
            AttachmentDocId = model.AttachmentDocId?.Trim(),
        };

    private void Validate(UpdateExternalAccountDataModel model)
    {
        var allowedUserNameCharacters = userManager.Options.User.AllowedUserNameCharacters;
        if (
            !model.UserName.HasValue()
            || model.UserName.Length > 256
            || (
                !string.IsNullOrEmpty(allowedUserNameCharacters)
                && model.UserName.Any(character => !allowedUserNameCharacters.Contains(character))
            )
        )
            throw new BusinessValidationException(ErrorMessages.InvalidUserName);

        if (!model.NationalId.HasValue())
            throw new BusinessValidationException(ErrorMessages.InvalidNationalId);

        if (!model.PhoneNumber.HasValue())
            throw new BusinessValidationException(ErrorMessages.PHONE_IS_REQUIRED);

        if (!model.Email.HasValue())
            throw new BusinessValidationException(ErrorMessages.EMAIL_IS_REQUIRED);

        if (!model.Email.IsValidEmail())
            throw new BusinessValidationException(ErrorMessages.EMAIL_NOT_VALID);

        if (!model.FullNameAr.HasValue())
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        if (model.NationalityId <= 0)
            throw new BusinessValidationException(ErrorMessages.NATIONALITY_NOT_EXIST);

        if (!model.AttachmentDocId.HasValue())
            throw new BusinessValidationException(ErrorMessages.ATTACHMENT_IS_REQUIRED);
    }

    private async Task EnsureNotUsedByAnotherUserAsync(
        UpdateExternalAccountDataModel model,
        UserProfile profile,
        CancellationToken cancellationToken
    )
    {
        var userId = profile.FkUserId;

        // Identity normalizes the lookup, so case-only changes still belong to the same user.
        if (model.UserName != profile.User.UserName)
        {
            var existingUser = await userManager.FindByNameAsync(model.UserName);
            if (existingUser is not null && existingUser.Id != userId)
                throw new BusinessValidationException(ErrorMessages.UserNameAlreadyExists);
        }

        if (
            model.NationalId != profile.NationalId
            && await userProfileRepository.NationalIdUsedByAnotherUserAsync(
                model.NationalId,
                userId,
                cancellationToken
            )
        )
            throw new BusinessValidationException(ErrorMessages.NationalIdAlreadyExists);

        if (
            !SameIgnoreCase(model.Email, profile.Email)
            && await userProfileRepository.EmailUsedByAnotherUserAsync(model.Email, userId, cancellationToken)
        )
            throw new BusinessValidationException(ErrorMessages.EmailAlreadyExists);

        if (
            model.PhoneNumber != profile.PhoneNumber
            && await userProfileRepository.PhoneNumberUsedByAnotherUserAsync(
                model.PhoneNumber,
                userId,
                cancellationToken
            )
        )
            throw new BusinessValidationException(ErrorMessages.PHONE_ALREADY_EXIST);
    }

    // A linked account's name/phone/email are the owner's values for some account types and the
    // entity's own for others (a company's name is the company's). So a column follows the profile
    // only where it currently equals the profile's old value. Runs before the profile is changed.
    private static void SyncLinkedAccounts(UserProfile profile, UpdateExternalAccountDataModel model)
    {
        foreach (var linkedAccount in profile.LinkedAccounts ?? [])
        {
            if (Same(linkedAccount.PhoneNumber, profile.PhoneNumber))
                linkedAccount.PhoneNumber = model.PhoneNumber;

            if (SameIgnoreCase(linkedAccount.Email, profile.Email))
                linkedAccount.Email = model.Email;

            // Governmental accounts store the English name in NameAr as well; it stays a copy
            // of whichever name it was copied from.
            if (Same(linkedAccount.NameAr, profile.FullNameAr))
                linkedAccount.NameAr = model.FullNameAr;
            else if (Same(linkedAccount.NameAr, profile.FullNameEn) && model.FullNameEn is not null)
                linkedAccount.NameAr = model.FullNameEn;

            if (Same(linkedAccount.Name, profile.FullNameEn) && model.FullNameEn is not null)
                linkedAccount.Name = model.FullNameEn;
        }
    }

    // The verified flags are left as they are: staff vouch for the change with the attachment.
    private static void UpdateProfile(UserProfile profile, UpdateExternalAccountDataModel model)
    {
        if (Same(profile.Phone, profile.PhoneNumber))
            profile.Phone = model.PhoneNumber;

        profile.NationalId = model.NationalId;
        profile.PhoneNumber = model.PhoneNumber;
        profile.Email = model.Email;
        profile.FullNameAr = model.FullNameAr;
        profile.FullNameEn = model.FullNameEn;
        profile.NationalityId = model.NationalityId;
    }

    // The tracked user is changed directly: UserManager.Set*Async saves on its own, which would
    // split the update from its audit row.
    private void UpdateLogin(ApplicationUser user, UpdateExternalAccountDataModel model)
    {
        var changed = false;

        if (user.Email != model.Email)
        {
            user.Email = model.Email;
            user.NormalizedEmail = userManager.NormalizeEmail(model.Email);
            changed = true;
        }

        if (user.PhoneNumber != model.PhoneNumber)
        {
            user.PhoneNumber = model.PhoneNumber;
            changed = true;
        }

        // Username is independent of national ID. A new stamp ends the user's current session
        // at its next token refresh when the login name changes.
        if (user.UserName != model.UserName)
        {
            user.UserName = model.UserName;
            user.NormalizedUserName = userManager.NormalizeName(model.UserName);
            user.SecurityStamp = Guid.NewGuid().ToString();
            changed = true;
        }

        if (changed)
            user.ConcurrencyStamp = Guid.NewGuid().ToString();
    }

    private static bool Same(string? left, string? right) => left.HasValue() && left == right;

    private static bool SameIgnoreCase(string? left, string? right) =>
        left.HasValue() && string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}
