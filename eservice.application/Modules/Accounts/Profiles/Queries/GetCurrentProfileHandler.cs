using AutoMapper;
using core.Models.Accounts.Profiles;
using core.Models.Orders;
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

namespace services.Modules.Accounts.Profiles.Queries;

internal sealed class GetCurrentProfileHandler(
    ILinkedAccountRepository linkedAccountRepository,
    ICapabilitiesHeadquarterRepository capabilitiesRepository,
    ISpeakerRepository speakerRepository,
    IGovernmentalRepository governmentalRepository,
    IProfessionalScientificHealthAssociationRepository professionalScientificHealthAssociationRepository,
    ITrainingCenterRepository trainingCenterRepository,
    IServiceRepository serviceRepository,
    IInvoiceRepository invoiceRepository,
    IMapper mapper,
    IUserContext userContext,
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    ICharitableOrganizationsRepository charitableOrganizationsRepository
) : IRequestHandler<GetCurrentProfileQuery, ProfileData>
{
    public async Task<ProfileData> Handle(GetCurrentProfileQuery request, CancellationToken cancellationToken)
    {
        // 1️⃣ Get linkedAccountId: use the requested id if provided, otherwise fall back to IUserContext
        int linkedAccountId;

        if (request.Id is not null)
        {
            linkedAccountId = (int)request.Id;
        }
        else
        {
            var (exist, contextLinkedAccountId) = userContext.LinkedAccountId;

            if (!exist)
                throw new UnauthorizedAccessException("Missing linkedAccountId.");

            if (contextLinkedAccountId <= 0)
                throw new UnauthorizedAccessException("Invalid linkedAccountId.");

            linkedAccountId = contextLinkedAccountId;
        }
        // 2️⃣ Load LinkedAccount
        var linkedAccount = await linkedAccountRepository.LoadLinkedAccountByUserIdAsync(
            linkedAccountId,
            cancellationToken
        );

        if (linkedAccount is null)
            throw new KeyNotFoundException("Linked account not found.");

        var userProfileEntity = (
            await userProfileRepository.FindByConditionAsync(x => x.Id == linkedAccount.UserProfileId)
        ).FirstOrDefault();

        var netUser = (
            await userRepository.FindByConditionAsync(x => x.Id == userProfileEntity.FkUserId)
        ).FirstOrDefault();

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
                    linkedAccountId,
                    cancellationToken
                );

                if (headquarter is null)
                    throw new InvalidOperationException("Headquarter not found.");

                // Map header info from headquarter as well
                profile.HeaderData.AccountManagerName = linkedAccount.Name;
                profile.HeaderData.AccountManagerNameAr = linkedAccount.NameAr;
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
                var speaker = await speakerRepository.GetByLinkedAccountIdAsync(linkedAccountId, cancellationToken);

                if (speaker is null)
                    throw new InvalidOperationException("Speaker not found.");

                // Map header info from speaker as well
                profile.HeaderData.AccountManagerName = linkedAccount.Name;
                profile.HeaderData.AccountManagerNameAr = linkedAccount.NameAr;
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
                    linkedAccountId,
                    cancellationToken
                );

                if (governmental is null)
                    throw new InvalidOperationException("Governmental data not found.");

                profile.HeaderData = mapper.Map<HeaderData>(linkedAccount);
                // Override header data with governmental specific data
                profile.HeaderData.AccountManagerName = linkedAccount.Name;
                profile.HeaderData.AccountManagerNameAr = linkedAccount.NameAr;
                profile.HeaderData.PhoneNumber = linkedAccount.PhoneNumber;
                profile.HeaderData.Email = userProfileEntity?.Email ?? "";
                profile.HeaderData.WebsiteUrl = governmental.WebsiteUrl;

                profile.GovernmentMainData = mapper.Map<GovernmentalMainData>(governmental);
                profile.AddressData = mapper.Map<AddressData>(governmental);
                profile.ArDocId = linkedAccount.ArDocId;
                profile.EnDocId = linkedAccount.EnDocId;
                profile.RequestId = linkedAccount.RequestId;
                profile.Id = linkedAccount.Id;
                break;
            // =============================
            // Professional Scientific Health Association ACCOUNT (12)
            // =============================
            case (int)EntitesTypesEnum.ProfessionalScientificHealthAssociation:
                var professionalScientificHealthAssociation =
                    await professionalScientificHealthAssociationRepository.GetByLinkedAccountIdAsync(
                        linkedAccountId,
                        cancellationToken
                    );

                if (professionalScientificHealthAssociation is null)
                    throw new InvalidOperationException("Professional Scientific Health Association data not found.");

                profile.HeaderData = mapper.Map<HeaderData>(linkedAccount);
                // Override header data with governmental specific data
                profile.HeaderData.AccountManagerName = linkedAccount.Name;
                profile.HeaderData.AccountManagerNameAr = linkedAccount.NameAr;
                profile.HeaderData.PhoneNumber = professionalScientificHealthAssociation.Phone;
                profile.HeaderData.Email = professionalScientificHealthAssociation.Email;
                profile.HeaderData.WebsiteUrl = professionalScientificHealthAssociation.WebsiteUrl;

                profile.ProfessionalScientificHealthAssociationMainData =
                    mapper.Map<ProfessionalScientificHealthAssociationMainData>(
                        professionalScientificHealthAssociation
                    );
                profile.AddressData = mapper.Map<AddressData>(professionalScientificHealthAssociation);
                profile.ArDocId = linkedAccount.ArDocId;
                profile.EnDocId = linkedAccount.EnDocId;
                break;
            // =============================
            // Charitable Organization ACCOUNT (13)
            // =============================
            case (int)EntitesTypesEnum.CharitableOrganization:
                var charitableOrganization =
                    await charitableOrganizationsRepository.GetByLinkedAccountIdAsync(
                        linkedAccountId,
                        cancellationToken
                    ) ?? throw new InvalidOperationException("Charitable Organization Account data not found.");
                profile.HeaderData = mapper.Map<HeaderData>(linkedAccount);
                // Override header data with Charitable Organization Account specific data
                profile.HeaderData.AccountManagerName = linkedAccount.Name;
                profile.HeaderData.AccountManagerNameAr = linkedAccount.NameAr;
                profile.HeaderData.PhoneNumber = charitableOrganization.Phone ?? "";
                profile.HeaderData.Email = charitableOrganization.Email ?? "";
                profile.HeaderData.WebsiteUrl = charitableOrganization.WebsiteUrl;

                profile.CharitableOrganizationMainData = mapper.Map<CharitableOrganizationMainData>(
                    charitableOrganization
                );
                profile.AddressData = mapper.Map<AddressData>(charitableOrganization);
                profile.ArDocId = linkedAccount.ArDocId;
                profile.EnDocId = linkedAccount.EnDocId;
                break;
            // =============================
            // Training Center ACCOUNT (14)
            // =============================
            case (int)EntitesTypesEnum.TrainingCenter:
                var trainingCenter = await trainingCenterRepository.GetByLinkedAccountIdAsync(
                    linkedAccountId,
                    cancellationToken
                );

                profile.HeaderData = mapper.Map<HeaderData>(linkedAccount);

                profile.HeaderData.AccountManagerName = linkedAccount.Name;
                profile.HeaderData.AccountManagerNameAr = linkedAccount.NameAr;
                profile.HeaderData.PhoneNumber = trainingCenter.CreationUser.PhoneNumber;
                profile.HeaderData.Email = trainingCenter.Email;
                profile.HeaderData.WebsiteUrl = trainingCenter.WebsiteUrl;

                profile.TrainingCenterMainData = mapper.Map<TrainingCenterMainData>(trainingCenter);
                profile.AddressData = mapper.Map<AddressData>(trainingCenter);
                profile.ArDocId = linkedAccount.ArDocId;
                profile.EnDocId = linkedAccount.EnDocId;
                break;
            // =============================
            // Default case for unsupported EntityTypeId
            // =============================
            default:
                throw new NotSupportedException($"Unsupported EntityTypeId: {linkedAccount.EntityTypeId}");
        }

        profile.HeaderData.UserName = netUser?.UserName;

        profile.linkedAccount = mapper.Map<LinkedAccountModel>(linkedAccount);
        return profile;
    }
}
