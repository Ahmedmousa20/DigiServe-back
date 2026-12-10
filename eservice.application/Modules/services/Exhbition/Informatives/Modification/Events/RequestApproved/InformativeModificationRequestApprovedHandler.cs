using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Informatives.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Utilities;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Informatives.Modification.Events.RequestApproved;

internal sealed class InformativeModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IInformativeModificationRepository informativeModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    IServicesCalenderModificationService servicesCalenderModificationService
) : INotificationHandler<InformativeModificationRequestApprovedEvent>
{
    public async Task Handle(
        InformativeModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var informativeModification = await informativeModificationRepository.GetByRequestNumber(
            notification.RequestNumber,
            cancellationToken
        );

        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == informativeModification.Informative.RequestNumber,
            cancellationToken
        );

        informativeModification.Informative.MergeNameChanges(informativeModification);
        mainInbox.MergeNameChanges(
            informativeModification.NameAr,
            informativeModification.NameEn,
            mainInbox.ShortName
        );
        if (informativeModification.IsPlaceChanged)
        {
            informativeModification.Informative.MergePlaceChanges(informativeModification);
            mainInbox.MergePlaceChanges(
                informativeModification.CityObject,
                informativeModification.Location,
                informativeModification.RegionObject
            );
        }

        if (informativeModification.IsDateChanged)
        {
            informativeModification.Informative.MergeDateChanges(informativeModification);
            mainInbox.MergeDateChanges(
                informativeModification.IssueDateGregorian,
                informativeModification.DueDateGregorian,
                informativeModification.TimeFrom,
                informativeModification.TimeTo,
                informativeModification.IssueDateHijri,
                informativeModification.DueDateHijri
            );
        }

        var model = new WorkshopModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Informative,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.InformativeModificationRequestApprovedEvent,
            RequestNumber = modificationInbox.RequestNumber,
            CreationUserRole = notification.Role,
            FkApplicantUserId = notification.ApplicantUserId,
            FkCreationUserId = notification.ActorUserId,
            FkStatusId = modificationInbox.FKStatusId,
            ApplicationNumber = modificationInbox.ApplicationNumber,
            FKServiceId = modificationInbox.FKServiceId,
            FkProcessId = modificationInbox.ProcessId,
            RoleNameEn = role?.RoleName ?? string.Empty,
            RoleNameAr = role?.RoleNameAr ?? string.Empty,
        };

        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        // Calendar docs are not collected on modifications, so this keeps the main request on the portal and
        // republishes it with the approved changes and the modification status.
        // مستندات روزنامة طلب التعديل تحل محل مستندات الطلب الأساسي بعد اعتماده
        await servicesCalenderModificationService.MergeIntoMainRequestAsync(
            notification.RequestNumber,
            mainInbox,
            cancellationToken
        );
        #endregion
    }
}
