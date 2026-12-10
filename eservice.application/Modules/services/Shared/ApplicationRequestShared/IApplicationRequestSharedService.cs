using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using Core.Models.Auth;
using core.Models.Services;
using static core.Enum.Enum;
using ServiceEntity = core.Entities.Master.Service;

namespace services.Modules.services.Shared.ApplicationRequestShared;

public interface IApplicationRequestSharedService
{
    Task<bool> IsExistingRequestAsync(string? requestNumber, CancellationToken cancellationToken);
    Task RemoveDraftIfExistsAsync(string? requestNumber, CancellationToken cancellationToken);
    Task<ApplicationInboxRequest?> GetInboxByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );

    Task<ApplicantDraft> CreateDraftAsync(
        string jsonValue,
        ServiceType serviceType,
        int linkedAccountId,
        Func<string> requestNumberFactory,
        CancellationToken cancellationToken
    );

    Task<ApplicantDraft> UpdateDraftAsync(string requestNumber, string jsonValue, CancellationToken cancellationToken);
    Task<CapabilitiesHeadquarter> GetLocationAsync(int? FKLocationId, CancellationToken cancellationToken);
    Task<LookUp> GetCityAsync(int? FKCityId, CancellationToken cancellationToken);
    Task<ServiceEntity> GetServiceAsync(int FKServiceId, CancellationToken cancellationToken);
    Task<EnumValue> GetEnumAsync(int enumId, CancellationToken cancellationToken);
    Task<Status> GetStatusAsync(int statusId, CancellationToken cancellationToken);
    void MapFromModelUrlsToServiceAttachment(ServiceAttachmentModel serviceAttachmentModel, string requestNumber);
    Task<LinkedAccount> GetLinkedAccountAsync(int linkedAccountId, CancellationToken cancellationToken);

    Task<(ApplicationUser User, ApplicationRole Role)> GetTargetAssigneeForReturnToHimAsync(
        string currentUserId,
        ApplicationInboxRequest applicationInboxRequest,
        CancellationToken cancellationToken = default
    );

    bool GetRequestLocalityClassification(
        int localAttendeesNumber,
        int internationalAttendeesNumber,
        double percent,
        int speakersCountriesCount,
        int localSpeakersNumber,
        int internationalSpeakersNumber,
        int localParticipantsNumber = 0,
        int internationalParticipantsNumber = 0
    );

    Task<bool> IsLocationCategoryTemporarySiteAsync(
        int locationCategoryId,
        CancellationToken cancellationToken = default
    );

    Task<(string? NameAr, string? NameEn)> GetEntityNameByTypeAsync(
        int entityTypeId,
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );
    Task<(string? NameAr, string? NameEn)> GetEntityCeoNameByTypeAsync(
        int entityTypeId,
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// رقم الترخيص والرقم الموحد للجهة حسب نوعها، ويرجع null للأنواع التي لا تملكهما
    /// </summary>
    Task<(string? LicenseNumber, string? UnionNumber)> GetEntityLicenseAndUnionNumberByTypeAsync(
        int entityTypeId,
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );
}
