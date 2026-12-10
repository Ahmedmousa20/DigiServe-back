using System.Linq.Expressions;
using core.Entities.Setting;
using core.Extensions;
using eservice.integration.SaudiMinistryCommerce.Service;
using FluentValidation;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using services.Modules.Accounts.LinkedAccounts.Commands.Register;
using Services.Error;
using static core.Enum.Enum;

namespace services.Validation.Orders.LinkedAccount;

public sealed class RegisterLinkedAccountValidator : AbstractValidator<RegisterLinkedAccountCommand>
{
    public RegisterLinkedAccountValidator(
        IStatusRepository statusRepository,
        ISaudiMinistryCommerceService saudiMinistryCommerceService,
        IUserProfileRepository userProfileRepository,
        IGenericRepository<CompanyActivity> companyRepository,
        IUserContext userContext,
        IGenericRepository<EntityType> entityTypeRepository,
        IGenericRepository<Otp> otpRepository,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
            {
                var profileId = userContext.ProfileId.Value;
                var companyTypeId = (int)EntityTypesEnum.Company;

                var exists = await linkedAccountRepository.AnyAsync(
                    x => x.CreationUserId == profileId &&
                         x.EntityTypeId == companyTypeId 
                         && x.StatusId != (int)LinkedAccountStatus.CanceledAccount
                );

                // Temporarily log or breakpoint here
                Console.WriteLine($"ProfileId: {profileId}, Exists: {exists}");

                return !exists;
            })
                    .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
        RuleFor(x => x.Model.UnionNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.COMMERCIAL_REGISTRY_NATIONAL_NUMBER_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.COMMERCIAL_REGISTRY_NATIONAL_NUMBER_IS_REQUIRED)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.COMMERCIAL_REGISTRY_NATIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600);

        RuleFor(x => x.Model.BuildingNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.BUILDING_NUMBER_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.BUILDING_NUMBER_IS_REQUIRED)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.BUILDING_NUMBER_VOILATE_LEGAL_LENGTH_600);

        RuleFor(x => x.Model.RegionName)
            .NotEmpty()
            .WithMessage(ErrorMessages.REGION_NAME_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.REGION_NAME_IS_REQUIRED)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.BUILDING_NUMBER_VOILATE_LEGAL_LENGTH_600);

        RuleFor(x => x.Model.LicanceCountryNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.LICENCE_COUNTRY_NUMBER_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.LICENCE_COUNTRY_NUMBER_IS_REQUIRED)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.LICENCE_COUNTRY_NUMBER_VOILATE_LEGAL_LENGTH_600);

        RuleFor(x => x.Model.PostNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.POST_NUMBER_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.POST_NUMBER_IS_REQUIRED)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.POST_NUMBER_VOILATE_LEGAL_LENGTH_600);

        RuleFor(x => x.Model.Street)
            .NotEmpty()
            .WithMessage(ErrorMessages.POST_NUMBER_IS_REQUIRED)
            .NotNull()
            .WithMessage(ErrorMessages.POST_NUMBER_IS_REQUIRED)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.STREET_VOILATE_LEGAL_LENGTH_600);

        RuleFor(x => x.Model.WebsiteUrl)
            .Must(x => Uri.TryCreate(x, UriKind.RelativeOrAbsolute, out var result))
            .WithMessage(ErrorMessages.INAVLID_WEBSITE_URL)
            .MaximumLength(2048)
            .WithMessage(ErrorMessages.WEBSITE_URL_VOILATE_LEGAL_LENGTH_600)
            .When(x => x.Model.WebsiteUrl.HasValue());

        RuleFor(x => x.Model.AdditionalNumber)
            .MaximumLength(600)
            .WithMessage(ErrorMessages.ADDITIONAL_NUMBER_VOILATE_LEGAL_LENGTH_600)
            .When(x => x.Model.AdditionalNumber.HasValue());

        RuleFor(x => x)
            .Must(x => x.Model.EntityTypeId.HasValue || x.Model.SubTypeId.HasValue)
            .WithMessage(ErrorMessages.ENTITTY_TYPE_IS_REQUIRED);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await entityTypeRepository.AnyAsync(x => x.Id == req.Model.EntityTypeId.Value, ct);
                }
            )
            .WithMessage(ErrorMessages.ENTITY_TYPE_NOT_EXIST)
            .When(x => x.Model.EntityTypeId.HasValue);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await entityTypeRepository.AnyAsync(x => x.Id == req.Model.SubTypeId.Value, ct);
                }
            )
            .WithMessage(ErrorMessages.ENTITY_TYPE_NOT_EXIST)
            .When(x => x.Model.SubTypeId.HasValue);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var commercialResponse = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
                        req.Model.UnionNumber,
                        ct
                    );

                    if (commercialResponse.Data is null)
                        return false;

                    var allowedActivitiesIds = commercialResponse.Data.crActivities.activityList.Select(x =>
                        x.activityID
                    );
                    Expression<Func<EntityType, bool>> entityTypeFilter = x =>
                        x.Id
                        == (req.Model.EntityTypeId.HasValue ? req.Model.EntityTypeId.Value : req.Model.SubTypeId.Value);

                    var entityType = await entityTypeRepository.FindByConditionAsync(entityTypeFilter, ct);

                    if (!entityType.ParentEntityTypeId.HasValue)
                        return req.Model.AnnualConfirmationDate.Date
                            == DateTime
                                .Parse(commercialResponse.Data.crBasicInfo.crConfirmDate.crConfirmDateGregorian)
                                .Date;

                    Expression<Func<CompanyActivity, bool>> legalActivitiesFilter = x =>
                        x.EntityTypeId
                        == (req.Model.EntityTypeId.HasValue ? req.Model.EntityTypeId.Value : req.Model.SubTypeId.Value);

                    var legalActivitiesIds = (
                        await companyRepository.FindByConditionAsync(legalActivitiesFilter)
                    ).Select(x => x.ExternalActivityId);

                    return allowedActivitiesIds.Intersect(legalActivitiesIds).Any()
                        && req.Model.AnnualConfirmationDate.Date
                            == DateTime
                                .Parse(commercialResponse.Data.crBasicInfo.crConfirmDate.crConfirmDateGregorian)
                                .Date;
                }
            )
            .WithMessage(ErrorMessages.UNION_NUMBER_ILLEGAL_OR_EXPIRED);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await statusRepository.AnyAsync(x => x.Id == req.Model.StatusId, ct);
                }
            )
            .WithMessage(ErrorMessages.STATUS_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var commercialResponse = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
                        req.Model.UnionNumber,
                        ct
                    );

                    return await otpRepository.AnyAsync(x =>
                        x.Code == req.Model.EmailVerificationCode
                        && x.Used
                          && x.Email == commercialResponse.Data.contactInformation.email
                    );
                }
            )
            .WithMessage(ErrorMessages.MUST_VERIFY_OWNER_EMAIL_FIRST);
    }
}
