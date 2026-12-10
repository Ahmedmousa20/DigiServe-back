using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using Core.Models.Auth;
using core.Models.Services;
using core.Models.SharedModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using infra.Repository.Modules.Accounts.Comapanies;
using infra.Repository.Modules.Accounts.Governmentals;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using infra.Repository.Modules.Accounts.Speakers;
using infra.Repository.Modules.Accounts.TrainingCenters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using services.Enum;
using static core.Enum.Enum;
using ServiceEntity = core.Entities.Master.Service;
using serviceTypeEnum = core.Enum.Enum.ServiceType;

namespace services.Modules.services.Shared.ApplicationRequestShared;

public class ApplicationRequestSharedService(
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IStatusRepository statusRepository,
    IGenericRepository<EnumValue> enumRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserRepository userRepository,
    ICompanyRepository companyRepository,
    IGovernmentalRepository governmentalRepository,
    ISpeakerRepository speakerRepository,
    IProfessionalScientificHealthAssociationRepository professionalScientificHealthAssociationRepository,
    ICharitableOrganizationsRepository charitableOrganizationsRepository,
    ITrainingCenterRepository trainingCenterRepository
) : IApplicationRequestSharedService
{
    public bool GetRequestLocalityClassification(
        int localAttendeesNumber,
        int internationalAttendeesNumber,
        double percent,
        int speakersCountriesCount,
        int localSpeakersNumber,
        int internationalSpeakersNumber,
        int localParticipantsNumber = 0,
        int internationalParticipantsNumber = 0
    )
    {
        // International takes priority: if the attendees, the speakers OR the participants exceed
        // the international ratio, or the speakers come from more than 3 countries, the event is
        // international (not local). It is only local when none of these international signals apply.
        var isInternational =
            IsInternationalByRatio(localAttendeesNumber, internationalAttendeesNumber, percent)
            || IsInternationalByRatio(localSpeakersNumber, internationalSpeakersNumber, percent)
            || IsInternationalByRatio(localParticipantsNumber, internationalParticipantsNumber, percent)
            || (speakersCountriesCount > 3);

        return !isInternational;
    }

    private static bool IsInternationalByRatio(int localNumber, int internationalNumber, double percent)
    {
        var total = localNumber + internationalNumber;

        if (total == 0)
            return false;

        return (double)internationalNumber / total >= percent;
    }

    public async Task<bool> IsExistingRequestAsync(string? requestNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            return false;

        return await applicationInboxRequestRepository.AnyAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );
    }

    public async Task RemoveDraftIfExistsAsync(string? requestNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            return;

        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    public async Task<ApplicationInboxRequest?> GetInboxByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );
    }

    public async Task<ApplicantDraft> CreateDraftAsync(
        string jsonValue,
        serviceTypeEnum serviceType,
        int linkedAccountId,
        Func<string> requestNumberFactory,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = jsonValue,
            ServiceType = serviceType,
            RequestNumber = requestNumberFactory(),
            FKLinkedAccountId = linkedAccountId,
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    public async Task<ApplicantDraft> UpdateDraftAsync(
        string requestNumber,
        string jsonValue,
        CancellationToken cancellationToken
    )
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        if (draft is null)
            throw new InvalidOperationException($"ApplicantDraft not found for RequestNumber '{requestNumber}'");

        draft.JsonValue = jsonValue;
        applicantDraftRepository.Update(draft);

        return draft;
    }

    public async Task<ServiceEntity> GetServiceAsync(int FKServiceId, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(x => x.Id == FKServiceId, cancellationToken);
    }

    public async Task<LookUp> GetCityAsync(int? FKCityId, CancellationToken cancellationToken)
    {
        return FKCityId != null
            ? await lookupRepository.FindByConditionAsync(x => x.Id == FKCityId, cancellationToken)
            : new LookUp();
    }

    public async Task<CapabilitiesHeadquarter> GetLocationAsync(int? FKLocationId, CancellationToken cancellationToken)
    {
        return FKLocationId != null
            ? await capabilitiesHeadquarterRepository.FindByConditionAsync(x => x.Id == FKLocationId, cancellationToken)
            : new CapabilitiesHeadquarter();
        ;
    }

    public async Task<Status> GetStatusAsync(int statusId, CancellationToken cancellationToken)
    {
        return await statusRepository.FindByConditionAsync(x => x.Id == statusId, cancellationToken);
    }

    public async Task<EnumValue> GetEnumAsync(int enumId, CancellationToken cancellationToken)
    {
        return await enumRepository.FindByConditionAsync(x => x.Id == enumId, cancellationToken);
    }

    public void MapFromModelUrlsToServiceAttachment(ServiceAttachmentModel serviceAttachmentModel, string requestNumber)
    {
        if (serviceAttachmentModel.Urls is not null)
        {
            var attachments = new List<ServiceAttachment>();

            foreach (var url in serviceAttachmentModel.Urls)
            {
                var attachment = new ServiceAttachment();
                attachment.AttachmentUrl = url;
                attachment.RequestNumber = requestNumber;

                attachments.Add(attachment);
            }

            serviceAttachmentRepository.AddRangeAsync(attachments);
        }
    }

    public async Task<LinkedAccount> GetLinkedAccountAsync(int linkedAccountId, CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(linkedAccountId, cancellationToken);
    }

    public async Task<(ApplicationUser User, ApplicationRole Role)> GetTargetAssigneeForReturnToHimAsync(
        string currentUserId,
        ApplicationInboxRequest applicationInboxRequest,
        CancellationToken cancellationToken = default
    )
    {
        (ApplicationUser User, List<ApplicationRole> Roles) nextAssigneeUser = default;

        if (
            currentUserId == applicationInboxRequest.GeneralManagerUserId
            && applicationInboxRequest.ManagerLicenceUserId.HasValue()
        )
            nextAssigneeUser = await userRepository.GetUserWithRolesByIdAsync(
                applicationInboxRequest.ManagerLicenceUserId,
                cancellationToken
            );
        else if (
            currentUserId == applicationInboxRequest.GeneralManagerUserId
            && applicationInboxRequest.EmployeeUserId.HasValue()
        )
            nextAssigneeUser = await userRepository.GetUserWithRolesByIdAsync(
                applicationInboxRequest.EmployeeUserId,
                cancellationToken
            );
        else if (
            currentUserId == applicationInboxRequest.ManagerLicenceUserId
            && applicationInboxRequest.EmployeeUserId.HasValue()
        )
            nextAssigneeUser = await userRepository.GetUserWithRolesByIdAsync(
                applicationInboxRequest.EmployeeUserId,
                cancellationToken
            );

        var heighNextRoleName = nextAssigneeUser
            .Roles.Select(x => x.RoleName)
            .Where(r => RoleNames.RoleRank.ContainsKey(r))
            .OrderBy(r => RoleNames.RoleRank[r])
            .First();

        return (nextAssigneeUser.User, nextAssigneeUser.Roles.Find(x => x.RoleName == heighNextRoleName));
    }

    public async Task<bool> IsLocationCategoryTemporarySiteAsync(
        int locationCategoryId,
        CancellationToken cancellationToken = default
    ) =>
        await enumRepository.AnyAsync(
            x =>
                x.Id == locationCategoryId
                && (
                    x.FkEnumMainId == (int)LocationType.TemporarySite
                    || x.FkEnumMainId == (int)LocationType.CommercialTemporarySite
                ),
            cancellationToken
        );

    #region get entity name

    public async Task<(string? NameAr, string? NameEn)> GetEntityNameByTypeAsync(
        int entityTypeId,
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        return entityTypeId switch
        {
            (int)EntitesTypesEnum.AuctionCompanies
            or (int)EntitesTypesEnum.PrivateSectorCompanies
            or (int)EntitesTypesEnum.ExhibitionAndConventionCompanies => await GetCompanyNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.GovernmentalOrganizationAccount => await GetGovernmentalNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.Speakers => await GetSpeakerNameAsync(linkedAccountId, cancellationToken),

            (int)EntitesTypesEnum.CapabilitiesHeadquarter => await GetCapabilitiesHeadquarterNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.ProfessionalScientificHealthAssociation =>
                await GetProfessionalScientificHealthAssociationNameAsync(linkedAccountId, cancellationToken),

            (int)EntitesTypesEnum.CharitableOrganization => await GetCharitableOrganizationNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.TrainingCenter => await GetTrainingCenterNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            _ => (null, null),
        };
    }

    public async Task<(string? NameAr, string? NameEn)> GetEntityCeoNameByTypeAsync(
        int entityTypeId,
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        return entityTypeId switch
        {
            (int)EntitesTypesEnum.AuctionCompanies
            or (int)EntitesTypesEnum.PrivateSectorCompanies
            or (int)EntitesTypesEnum.ExhibitionAndConventionCompanies => await GetCompanyCeoNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.Speakers => await GetSpeakerNameAsync(linkedAccountId, cancellationToken),

            (int)EntitesTypesEnum.CapabilitiesHeadquarter => await GetCapabilitiesHeadquarterCeoNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.ProfessionalScientificHealthAssociation =>
                await GetProfessionalScientificHealthAssociationCeoNameAsync(linkedAccountId, cancellationToken),

            (int)EntitesTypesEnum.CharitableOrganization => await GetCharitableOrganizationCeoNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntitesTypesEnum.TrainingCenter => await GetTrainingCenterCeoNameAsync(
                linkedAccountId,
                cancellationToken
            ),

            _ => (null, null),
        };
    }

    private async Task<(string? NameAr, string? NameEn)> GetCompanyNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var company = await companyRepository.FindByConditionAsync(
            x => x.LinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return company is null ? (null, null) : (company.NameAr, company.Name);
    }

    private async Task<(string? NameAr, string? NameEn)> GetGovernmentalNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var governmental = await governmentalRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return governmental is null ? (null, null) : (governmental.Name, governmental.Name);
    }

    private async Task<(string? NameAr, string? NameEn)> GetSpeakerNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var speaker = await speakerRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return speaker is null ? (null, null) : (speaker.FullNameAr, speaker.FullNameEn);
    }

    private async Task<(string? NameAr, string? NameEn)> GetCapabilitiesHeadquarterNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var capabilitiesHeadquarter = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return capabilitiesHeadquarter is null
            ? (null, null)
            : (capabilitiesHeadquarter.NameAr, capabilitiesHeadquarter.NameEn);
    }

    private async Task<(string? NameAr, string? NameEn)> GetProfessionalScientificHealthAssociationNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var association = await professionalScientificHealthAssociationRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return association is null
            ? (NameAr: null, NameEn: null)
            : (NameAr: association.AssociationName, NameEn: association.AssociationName);
    }

    private async Task<(string? NameAr, string? NameEn)> GetCharitableOrganizationNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var charitableOrganization = await charitableOrganizationsRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return charitableOrganization is null
            ? (NameAr: null, NameEn: null)
            : (NameAr: charitableOrganization.AssociationName, NameEn: charitableOrganization.AssociationName);
    }

    private async Task<(string? NameAr, string? NameEn)> GetTrainingCenterNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var trainingCenter = await trainingCenterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return trainingCenter is null
            ? (NameAr: null, NameEn: null)
            : (NameAr: trainingCenter.AssociationName, NameEn: trainingCenter.AssociationName);
    }

    private async Task<(string? NameAr, string? NameEn)> GetCompanyCeoNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var company = await companyRepository.FindByConditionAsync(
            x => x.LinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return company is null ? (null, null) : (company.OwnerName, company.OwnerName);
    }

    private async Task<(string? NameAr, string? NameEn)> GetCapabilitiesHeadquarterCeoNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var capabilitiesHeadquarter = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return capabilitiesHeadquarter is null
            ? (null, null)
            : (capabilitiesHeadquarter.CEONameAr, capabilitiesHeadquarter.CEONameEn);
    }

    private async Task<(string? NameAr, string? NameEn)> GetProfessionalScientificHealthAssociationCeoNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var association = await professionalScientificHealthAssociationRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return association is null
            ? (null, null)
            : (association.OwnerOrExecutiveManagerName, association.OwnerOrExecutiveManagerName);
    }

    private async Task<(string? NameAr, string? NameEn)> GetCharitableOrganizationCeoNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var charitableOrganization = await charitableOrganizationsRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return charitableOrganization is null
            ? (null, null)
            : (charitableOrganization.OwnerOrExecutiveManagerName, charitableOrganization.OwnerOrExecutiveManagerName);
    }

    private async Task<(string? NameAr, string? NameEn)> GetTrainingCenterCeoNameAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var trainingCenter = await trainingCenterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return trainingCenter is null
            ? (null, null)
            : (trainingCenter.OwnerOrExecutiveManagerName, trainingCenter.OwnerOrExecutiveManagerName);
    }

    #endregion

    #region get entity license and union number

    public async Task<(string? LicenseNumber, string? UnionNumber)> GetEntityLicenseAndUnionNumberByTypeAsync(
        int entityTypeId,
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        return entityTypeId switch
        {
            (int)EntityTypesEnum.Company
            or (int)EntitesTypesEnum.ExhibitionAndConventionCompanies
            or (int)EntitesTypesEnum.AuctionCompanies => await GetCompanyLicenseAndUnionNumberAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntityTypesEnum.CapabilitiesHeadquarter
            or (int)EntityTypesEnum.ExhibitionAndConferenceCenter
            or (int)EntityTypesEnum.Hotels => await GetCapabilitiesHeadquarterLicenseAndUnionNumberAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntityTypesEnum.ProfessionalScientificHealthAssociation =>
                await GetProfessionalScientificHealthAssociationLicenseAndUnionNumberAsync(
                    linkedAccountId,
                    cancellationToken
                ),

            (int)EntityTypesEnum.CharitableOrganization => await GetCharitableOrganizationLicenseAndUnionNumberAsync(
                linkedAccountId,
                cancellationToken
            ),

            (int)EntityTypesEnum.TrainingCenter => await GetTrainingCenterLicenseAndUnionNumberAsync(
                linkedAccountId,
                cancellationToken
            ),

            // المتحدث والجهة الحكومية ليس لديهما رقم ترخيص أو رقم موحد
            _ => (null, null),
        };
    }

    private async Task<(string? LicenseNumber, string? UnionNumber)> GetCompanyLicenseAndUnionNumberAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var company = await companyRepository.FindByConditionAsync(
            x => x.LinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return company is null
            ? (LicenseNumber: null, UnionNumber: null)
            : (LicenseNumber: company.LicanceCountryNumber, UnionNumber: company.UnionNumber);
    }

    private async Task<(
        string? LicenseNumber,
        string? UnionNumber
    )> GetCapabilitiesHeadquarterLicenseAndUnionNumberAsync(int linkedAccountId, CancellationToken cancellationToken)
    {
        var capabilitiesHeadquarter = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return capabilitiesHeadquarter is null
            ? (LicenseNumber: null, UnionNumber: null)
            : (
                LicenseNumber: capabilitiesHeadquarter.MyCountryLicenseNumber,
                UnionNumber: capabilitiesHeadquarter.UnionNumber
            );
    }

    private async Task<(
        string? LicenseNumber,
        string? UnionNumber
    )> GetProfessionalScientificHealthAssociationLicenseAndUnionNumberAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var association = await professionalScientificHealthAssociationRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return association is null
            ? (LicenseNumber: null, UnionNumber: null)
            : (LicenseNumber: association.LicenseNumber, UnionNumber: association.UnionNumber);
    }

    private async Task<(
        string? LicenseNumber,
        string? UnionNumber
    )> GetCharitableOrganizationLicenseAndUnionNumberAsync(int linkedAccountId, CancellationToken cancellationToken)
    {
        var charitableOrganization = await charitableOrganizationsRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return charitableOrganization is null
            ? (LicenseNumber: null, UnionNumber: null)
            : (LicenseNumber: charitableOrganization.LicenseNumber, UnionNumber: charitableOrganization.UnionNumber);
    }

    private async Task<(string? LicenseNumber, string? UnionNumber)> GetTrainingCenterLicenseAndUnionNumberAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        var trainingCenter = await trainingCenterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == linkedAccountId,
            cancellationToken
        );

        return trainingCenter is null
            ? (LicenseNumber: null, UnionNumber: null)
            : (LicenseNumber: trainingCenter.LicenseNumber, UnionNumber: trainingCenter.UnionNumber);
    }

    #endregion
}
