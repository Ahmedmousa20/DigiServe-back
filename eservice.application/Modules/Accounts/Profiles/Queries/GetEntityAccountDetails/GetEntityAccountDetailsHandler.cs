using AutoMapper;
using core.Models.Accounts.Profiles;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using infra.Repository.Modules.Accounts.Governmentals;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using infra.Repository.Modules.Accounts.Speakers;
using infra.Repository.Modules.Accounts.TrainingCenters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.UserContext;
using MediatR;
using services.Enum;
using services.Modules.Accounts.Profiles.Queries.GetEntityAccountDetails;

namespace services.Modules.Accounts.Profiles.Queries;

internal sealed class GetEntityAccountDetailsHandler(
    ILinkedAccountRepository linkedAccountRepository,
    ICapabilitiesHeadquarterRepository capabilitiesRepository,
    IUserProfileRepository userProfileRepository,
    ISpeakerRepository speakerRepository,
    IGovernmentalRepository governmentalRepository,
    IProfessionalScientificHealthAssociationRepository professionalScientificHealthAssociationRepository,
    ICharitableOrganizationsRepository charitableOrganizationsRepository,
    ITrainingCenterRepository trainingCenterRepository,
    IServiceRepository serviceRepository,
    IInvoiceRepository invoiceRepository,
    IMapper mapper,
    IUserContext userContext,
    IUserRepository userRepository
) : IRequestHandler<GetEntityAccountDetailsQuery, ProfileData>
{
    public async Task<ProfileData> Handle(GetEntityAccountDetailsQuery request, CancellationToken cancellationToken)
    {
        // 2️⃣ Load LinkedAccount

        var linkedAccount = await linkedAccountRepository.LoadLinkedAccountByUserIdAsync(
            request.linkedAccountId,
            cancellationToken
        );

        var userProfileEntity = (
            await userProfileRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == linkedAccount.UserProfileId,
                x => x.Nationality,
                x => x.Region,
                x => x.City,
                x => x.EducationLevel,
                x => x.Gender
            )
        ).FirstOrDefault();

        if (linkedAccount is null)
            throw new KeyNotFoundException("Linked account not found.");

        var profile = mapper.Map<ProfileData>(linkedAccount);

        // 3️⃣ Fetch Invoices
        var invoice = await invoiceRepository.GetLastInvoiceByRequestIdAsync(
            linkedAccount.RequestId,
            cancellationToken
        );
        if (invoice != null)
        {
            profile.InvoiceData = mapper.Map<InvoiceData>(invoice);
        }

        // 4️⃣ Fetch Available Services
        var services = await serviceRepository.GetAvailableServicesByEntityTypeId(
            linkedAccount.EntityTypeId,
            cancellationToken
        );
        profile.AvailableServices = mapper.Map<List<AvailableServiceData>>(services);

        switch (linkedAccount.EntityTypeId)
        {
            // =============================
            // COMPANY (1,2,3)
            // =============================
            case (int)EntitesTypesEnum.ExhibitionAndConventionCompanies:
            case (int)EntitesTypesEnum.PrivateSectorCompanies:
            case (int)EntitesTypesEnum.AuctionCompanies:
                var company = linkedAccount.Company ?? throw new InvalidOperationException("Company not found.");
                profile.HeaderData = mapper.Map<HeaderData>(linkedAccount);
                profile.CompanyMainData = mapper.Map<CompanyMainData>(company);
                profile.AddressData = mapper.Map<AddressData>(company);
                break;
            // =============================
            // CAPABILITIES HEADQUARTER (4)
            // =============================
            case (int)EntitesTypesEnum.CapabilitiesHeadquarter:
                var headquarter = await capabilitiesRepository.GetByLinkedAccountIdAsync(
                    request.linkedAccountId,
                    cancellationToken
                );

                if (headquarter is null)
                    throw new InvalidOperationException("Headquarter not found.");

                // Map header info from headquarter as well
                profile.HeaderData.AccountManagerName = headquarter.NameEn;
                profile.HeaderData.AccountManagerNameAr = headquarter.NameAr;
                profile.HeaderData.PhoneNumber = headquarter.Phone;
                profile.HeaderData.Email = headquarter.Email;
                profile.HeaderData.WebsiteUrl = headquarter.WebsiteUrl;

                profile.AddressData = mapper.Map<AddressData>(headquarter);
                profile.CapabilitiesHeadquarterMainData = mapper.Map<CapabilitiesHeadquarterMainData>(headquarter);
                break;
            // =============================
            // SPEAKER (10)
            // =============================
            case (int)EntitesTypesEnum.Speakers:
                var speaker = await speakerRepository.GetByLinkedAccountIdAsync(
                    request.linkedAccountId,
                    cancellationToken
                );

                if (speaker is null)
                    throw new InvalidOperationException("Speaker not found.");

                // Map header info from speaker as well
                profile.HeaderData.AccountManagerName = speaker.FullNameEn;
                profile.HeaderData.AccountManagerNameAr = speaker.FullNameAr;
                profile.HeaderData.PhoneNumber = speaker.Phone;
                profile.HeaderData.Email = speaker.Email;

                profile.SpeakerMainData = mapper.Map<SpeakerMainData>(speaker);
                profile.SpeakerPastEvents = mapper.Map<List<SpeakerPastEventData>>(speaker.SpeakerEvents);
                break;
            // =============================
            // GOVERNMENTAL ORGANIZATION ACCOUNT (11)
            // =============================
            case (int)EntitesTypesEnum.GovernmentalOrganizationAccount:
                var governmental = await governmentalRepository.GetByLinkedAccountIdAsync(
                    request.linkedAccountId,
                    cancellationToken
                );

                if (governmental is null)
                    throw new InvalidOperationException("Governmental data not found.");

                profile.HeaderData = mapper.Map<HeaderData>(linkedAccount);
                // Override header data with governmental specific data
                profile.HeaderData.AccountManagerName = governmental.Name;
                profile.HeaderData.AccountManagerNameAr = governmental.Name;
                profile.HeaderData.PhoneNumber = linkedAccount.PhoneNumber;
                profile.HeaderData.Email = userProfileEntity?.Email ?? "";
                profile.HeaderData.WebsiteUrl = governmental.WebsiteUrl;
                profile.GovernmentMainData = mapper.Map<GovernmentalMainData>(governmental);
                profile.AddressData = mapper.Map<AddressData>(governmental);
                profile.ArDocId = linkedAccount.ArDocId;
                profile.EnDocId = linkedAccount.EnDocId;
                break;

            // ==========================================================
            // PROFESSIONAL SCIENTIFIC HEALTH ASSOCIATION
            // ==========================================================
            case (int)EntitesTypesEnum.ProfessionalScientificHealthAssociation:
                {
                    var association = await professionalScientificHealthAssociationRepository.FindByConditionAsync(
                        x => x.FkLinkedAccountId == request.linkedAccountId,
                        cancellationToken
                    );

                    if (association is null)
                    {
                        throw new InvalidOperationException("Professional scientific health association data not found.");
                    }

                    profile.HeaderData.AccountManagerName = association.AssociationName;
                    profile.HeaderData.AccountManagerNameAr = association.AssociationName;
                    profile.HeaderData.PhoneNumber = association.Phone;
                    profile.HeaderData.Email = association.Email;
                    profile.HeaderData.WebsiteUrl = association.WebsiteUrl;

                    profile.ProfessionalScientificHealthAssociationMainData =
                        mapper.Map<ProfessionalScientificHealthAssociationMainData>(association);

                    profile.AddressData = mapper.Map<AddressData>(association);

                    break;
                }

            // ==========================================================
            // CHARITABLE ORGANIZATION
            // ==========================================================
            case (int)EntitesTypesEnum.CharitableOrganization:
                {
                    var charitableOrganization = await charitableOrganizationsRepository.FindByConditionAsync(
                        x => x.FkLinkedAccountId == request.linkedAccountId,
                        cancellationToken
                    );

                    if (charitableOrganization is null)
                    {
                        throw new InvalidOperationException("Charitable organization data not found.");
                    }

                    profile.HeaderData.AccountManagerName = charitableOrganization.AssociationName;

                    profile.HeaderData.AccountManagerNameAr = charitableOrganization.AssociationName;

                    profile.HeaderData.PhoneNumber = charitableOrganization.Phone;

                    profile.HeaderData.Email = charitableOrganization.Email;

                    profile.HeaderData.WebsiteUrl = charitableOrganization.WebsiteUrl;

                    profile.CharitableOrganizationMainData = mapper.Map<CharitableOrganizationMainData>(
                        charitableOrganization
                    );

                    profile.AddressData = mapper.Map<AddressData>(charitableOrganization);

                    break;
                }

            // ==========================================================
            // TRAINING CENTER
            // ==========================================================
            case (int)EntitesTypesEnum.TrainingCenter:
                {
                    var trainingCenter = await trainingCenterRepository.FindByConditionAsync(
                        x => x.FkLinkedAccountId == request.linkedAccountId,
                        cancellationToken
                    );

                    if (trainingCenter is null)
                    {
                        throw new InvalidOperationException("Training center data not found.");
                    }

                    profile.HeaderData.AccountManagerName = trainingCenter.AssociationName;

                    profile.HeaderData.AccountManagerNameAr = trainingCenter.AssociationName;

                    profile.HeaderData.Email = trainingCenter.Email;

                    profile.HeaderData.WebsiteUrl = trainingCenter.WebsiteUrl;

                    profile.TrainingCenterMainData = mapper.Map<TrainingCenterMainData>(trainingCenter);

                    profile.AddressData = mapper.Map<AddressData>(trainingCenter);

                    break;
                }

            default:
                throw new NotSupportedException($"Unsupported EntityTypeId: {linkedAccount.EntityTypeId}");
        }

        var netUser = (
            await userRepository.FindByConditionAsync(x => x.Id == userProfileEntity.FkUserId)
        ).FirstOrDefault();

        profile.HeaderData.NationalityAr = userProfileEntity?.Nationality?.LookupAr;
        profile.HeaderData.NationalityEn = userProfileEntity?.Nationality?.LookupEn;
        profile.HeaderData.BirthDate = userProfileEntity?.BirthDate;
        profile.HeaderData.GenderAr = userProfileEntity?.Gender?.LookupAr;
        profile.HeaderData.GenderEn = userProfileEntity?.Gender?.LookupEn;
        profile.HeaderData.EducationLevelAr = userProfileEntity?.EducationLevel?.LookupAr;
        profile.HeaderData.EducationLevelEn = userProfileEntity?.EducationLevel?.LookupEn;
        profile.HeaderData.RegionAr = userProfileEntity?.Region?.LookupAr;
        profile.HeaderData.RegionEn = userProfileEntity?.Region?.LookupEn;
        profile.HeaderData.CityAr = userProfileEntity?.City?.SubLookupAr;
        profile.HeaderData.CityEn = userProfileEntity?.City?.SubLookupEn;
        profile.HeaderData.UserName = netUser?.UserName;
        profile.HeaderData.NationalId = userProfileEntity?.NationalId;
        return profile;
    }
}
