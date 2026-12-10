using System.Net;
using AutoMapper;
using core.Entities.Setting;
using Core.Exceptions;
using Core.Models.Login;
using core.Models.Orders;
using eservice.integration.SaudiMinistryCommerce.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Enum;
using services.Modules.Accounts.CapabilitiesHeadquarters;
using Services.Error;

public sealed class CheckingActivitiesCommercialRegisterHandler
    : IRequestHandler<CheckingActivitiesCommercialRegisterCommand, UserProfileModel>
{
    private readonly ISaudiMinistryCommerceService saudiMinistryCommerceService;
    private readonly IGenericRepository<CompanyActivity> companyRepository;
    private readonly IUserProfileRepository userProfileRepository;
    private readonly IUserContext userContext;
    private readonly IMapper mapper;

    public CheckingActivitiesCommercialRegisterHandler(
        ISaudiMinistryCommerceService saudiMinistryCommerceService,
        IGenericRepository<CompanyActivity> companyRepository,
        IUserProfileRepository userProfileRepository,
        IUserContext userContext,
        IMapper mapper
    )
    {
        this.saudiMinistryCommerceService = saudiMinistryCommerceService;
        this.companyRepository = companyRepository;
        this.userProfileRepository = userProfileRepository;
        this.userContext = userContext;
        this.mapper = mapper;
    }

    public async Task<UserProfileModel> Handle(
        CheckingActivitiesCommercialRegisterCommand request,
        CancellationToken cancellationToken
    )
    {
        // =========================================================
        // 🔹 1. CALL COMMERCIAL REGISTER
        // =========================================================
        var commercialResponse = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
            request.UnionNumber,
            cancellationToken
        );

        if (commercialResponse?.Data is null)
            throw new BusinessValidationExceptionWiithStatusCode(
                commercialResponse.Error.MessageKey,
                HttpStatusCode.BadRequest
            );

        // =========================================================
        // 🔹 2. VALIDATE DATE
        // =========================================================
        if (
            !DateTime.TryParse(
                commercialResponse.Data.crBasicInfo?.crConfirmDate?.crConfirmDateGregorian,
                out var confirmDate
            )
        )
        {
            throw new BusinessValidationExceptionWiithStatusCode(
                ErrorMessages.UNION_NUMBER_ILLEGAL_OR_EXPIRED,
                HttpStatusCode.BadRequest
            );
        }

        confirmDate = confirmDate.Date;

        if (confirmDate < DateTime.UtcNow.Date)
        {
            throw new BusinessValidationExceptionWiithStatusCode(
                ErrorMessages.UNION_NUMBER_ILLEGAL_OR_EXPIRED,
                HttpStatusCode.BadRequest
            );
        }

        // =========================================================
        // 🔹 3. COMMERCIAL ACTIVITIES
        // =========================================================
        var commercialActivities =
            commercialResponse
                .Data.crActivities?.activityList?.Select(x => x.activityID)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet() ?? new HashSet<string>();

        // Hosting venues only need a valid, non-expired register here; the activity restriction
        // (823006 for "مراكز ومعارض ومؤتمرات") is applied later on the chosen facility classification.
        var isHostingVenue = request.entityTypeId == (int)EntitesTypesEnum.CapabilitiesHeadquarter;

        if (!commercialActivities.Any() && !isHostingVenue)
        {
            throw new BusinessValidationExceptionWiithStatusCode(
                ErrorMessages.UNION_NUMBER_ILLEGAL_OR_EXPIRED,
                HttpStatusCode.BadRequest
            );
        }

        // =========================================================
        // 🔹 4. DB ACTIVITIES
        // =========================================================
        if (request.entityTypeId != (int)EntitesTypesEnum.PrivateSectorCompanies && !isHostingVenue)
        {
            var legalActivities = await companyRepository.FindByConditionAsync(x =>
                x.EntityTypeId == request.entityTypeId
            );

            var legalActivityIds = legalActivities.Select(x => x.ExternalActivityId.ToString()).ToHashSet();

            // =========================================================
            // 🔹 5. MATCH VALIDATION
            // =========================================================
            var hasMatch = commercialActivities.Any(id => legalActivityIds.Contains(id));

            if (!hasMatch)
            {
                throw new BusinessValidationExceptionWiithStatusCode(
                    ErrorMessages.ACTIVITY_REGISTERED_IN_COMMERCIAL_REGISTER_IS_NOT_PERMITTED_FOR_THIS_TYPE_OF_ACCOUNT,
                    HttpStatusCode.BadRequest
                );
            }

            // =========================================================
            // 🔥 6. SUCCESS → BUILD USER PROFILE RESPONSE
            // =========================================================
        }
        var userProfile = await userProfileRepository.LoadUserProfileAsync(userContext.UserId.Value, cancellationToken);

        var model = mapper.Map<UserProfileModel>(userProfile);

        var company = commercialResponse.Data.MapToLinkedAccountModel(userProfile.User);
        company.HasExhibitionCentersActivity = CapabilitiesHeadquarterActivityRules.HasExhibitionCentersActivity(
            commercialActivities
        );

        var linkedAccount = new LinkedAccountModel
        {
            Name = userProfile.FullNameEn,
            NameAr = userProfile.FullNameAr,
            Email = userProfile.Email,
            PhoneNumber = userProfile.PhoneNumber,
            Company = company,
        };

        model.LinkedAccount = linkedAccount;
        model.LinkedAccounts.Add(linkedAccount);

        return model;
    }
}
