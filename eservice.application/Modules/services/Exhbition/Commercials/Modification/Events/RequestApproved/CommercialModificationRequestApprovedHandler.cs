using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Commercials.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Utilities;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Commercials.Modification.Events.RequestApproved;

internal sealed class CommercialModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    ICommercialModificationRepository commercialModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    IServicesCalenderModificationService servicesCalenderModificationService
) : INotificationHandler<CommercialModificationRequestApprovedEvent>
{
    public async Task Handle(
        CommercialModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var commercialModification = await commercialModificationRepository.GetByRequestNumber(
            notification.RequestNumber,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == commercialModification.Commercial.RequestNumber,
            cancellationToken
        );

        commercialModification.Commercial.MergeNameChanges(commercialModification);
        // TODO: When modification development approved, please don't forget to set short name and make sure data consistency (Written by: Ahmed Basha)
        mainInbox.MergeNameChanges(commercialModification.NameAr, commercialModification.NameEn, mainInbox.ShortName);
        if (commercialModification.IsPlaceChanged)
        {
            commercialModification.Commercial.MergePlaceChanges(commercialModification);
            mainInbox.MergePlaceChanges(
                commercialModification.CityObject,
                commercialModification.Location,
                commercialModification.RegionObject
            );
        }

        if (commercialModification.IsDateChanged)
        {
            commercialModification.Commercial.MergeDateChanges(commercialModification);
            mainInbox.MergeDateChanges(
                commercialModification.IssueDateGregorian,
                commercialModification.DueDateGregorian,
                commercialModification.TimeFrom,
                commercialModification.TimeTo,
                commercialModification.IssueDateHijri,
                commercialModification.DueDateHijri
            );
        }

        var model = new WorkshopModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Commercial,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.CommercialModificationRequestApprovedEvent,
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
