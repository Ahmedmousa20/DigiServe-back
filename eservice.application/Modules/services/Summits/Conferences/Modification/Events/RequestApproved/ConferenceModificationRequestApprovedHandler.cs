using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.Conferences.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Utilities;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Conferences.Modification.Events.RequestApproved;

internal sealed class ConferenceModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IConferenceModificationRepository conferenceModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    IServicesCalenderModificationService servicesCalenderModificationService
) : INotificationHandler<ConferenceModificationRequestApprovedEvent>
{
    public async Task Handle(
        ConferenceModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var conferenceModification = await conferenceModificationRepository.GetByRequestNumber(
            notification.RequestNumber,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == conferenceModification.Conference.RequestNumber,
            cancellationToken
        );

        conferenceModification.Conference.MergeNameChanges(conferenceModification);
        // TODO: When modification development approved, please don't forget to set short name and make sure data consistency (Written by: Ahmed Basha)
        mainInbox.MergeNameChanges(conferenceModification.NameAr, conferenceModification.NameEn, mainInbox.ShortName);
        if (conferenceModification.IsPlaceChanged)
        {
            conferenceModification.Conference.MergePlaceChanges(conferenceModification);
            mainInbox.MergePlaceChanges(
                conferenceModification.CityObject,
                conferenceModification.Location,
                conferenceModification.RegionObject
            );
        }

        if (conferenceModification.IsDateChanged)
        {
            conferenceModification.Conference.MergeDateChanges(conferenceModification);
            mainInbox.MergeDateChanges(
                conferenceModification.IssueDateGregorian,
                conferenceModification.DueDateGregorian,
                conferenceModification.TimeFrom,
                conferenceModification.TimeTo,
                conferenceModification.IssueDateHijri,
                conferenceModification.DueDateHijri
            );
        }

        var model = new ConferenceModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Conference,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.ConferenceModificationRequestApprovedEvent,
            RequestNumber = modificationInbox.RequestNumber,
            CreationUserRole = notification.Role,
            FkApplicantUserId = notification.ApplicantUserId,
            FkCreationUserId = notification.ActorUserId,
            FkStatusId = modificationInbox.FKStatusId,
            ApplicationNumber = modificationInbox.ApplicationNumber,
            FKServiceId = modificationInbox.FKServiceId,
            FkProcessId = modificationInbox.ProcessId,
            RoleNameEn = role.RoleName,
            RoleNameAr = role.RoleNameAr,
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
