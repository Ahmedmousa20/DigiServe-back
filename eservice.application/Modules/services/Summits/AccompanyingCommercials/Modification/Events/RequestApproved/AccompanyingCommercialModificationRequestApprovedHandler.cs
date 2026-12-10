using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Events.RequestApproved;
using services.Utilities;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.AccompanyingCommercials.Modification.Events.RequestApproved;

internal sealed class AccompanyingCommercialModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IAccompanyingCommercialModificationRepository AccompanyingCommercialModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    IServicesCalenderModificationService servicesCalenderModificationService
) : INotificationHandler<AccompanyingCommercialModificationRequestApprovedEvent>
{
    public async Task Handle(
        AccompanyingCommercialModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercialModification = await AccompanyingCommercialModificationRepository.GetByRequestNumber(
            notification.RequestNumber,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == AccompanyingCommercialModification.AccompanyingCommercial.RequestNumber,
            cancellationToken
        );

        AccompanyingCommercialModification.AccompanyingCommercial.MergeNameChanges(AccompanyingCommercialModification);
        // TODO: When modification development approved, please don't forget to set short name and make sure data consistency (Written by: Ahmed Basha)
        mainInbox.MergeNameChanges(
            AccompanyingCommercialModification.NameAr,
            AccompanyingCommercialModification.NameEn,
            mainInbox.ShortName
        );
        if (AccompanyingCommercialModification.IsPlaceChanged)
        {
            AccompanyingCommercialModification.AccompanyingCommercial.MergePlaceChanges(
                AccompanyingCommercialModification
            );
            mainInbox.MergePlaceChanges(
                AccompanyingCommercialModification.CityObject,
                AccompanyingCommercialModification.Location,
                AccompanyingCommercialModification.RegionObject
            );
        }

        if (AccompanyingCommercialModification.IsDateChanged)
        {
            AccompanyingCommercialModification.AccompanyingCommercial.MergeDateChanges(
                AccompanyingCommercialModification
            );
            mainInbox.MergeDateChanges(
                AccompanyingCommercialModification.IssueDateGregorian,
                AccompanyingCommercialModification.DueDateGregorian,
                AccompanyingCommercialModification.TimeFrom,
                AccompanyingCommercialModification.TimeTo,
                AccompanyingCommercialModification.IssueDateHijri,
                AccompanyingCommercialModification.DueDateHijri
            );
        }

        var model = new WorkshopModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.AccompanyingCommercial,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.AccompanyingCommercialModificationRequestApprovedEvent,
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
