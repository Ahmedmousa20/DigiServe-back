using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Consumptives.New;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Utilities;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Events.RequestApproved;

internal sealed class ConsumptiveModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IConsumptiveModificationRepository ConsumptiveModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    IGenericRepository<ConsumptiveDates> consumptiveDatesRepository,
    IMapper mapper,
    IServicesCalenderModificationService servicesCalenderModificationService
) : INotificationHandler<ConsumptiveModificationRequestApprovedEvent>
{
    public async Task Handle(
        ConsumptiveModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var ConsumptiveModification = await ConsumptiveModificationRepository.GetByRequestNumber(
            notification.RequestNumber,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == ConsumptiveModification.Consumptive.RequestNumber,
            cancellationToken
        );

        ConsumptiveModification.Consumptive.MergeNameChanges(ConsumptiveModification);
        // TODO: When modification development approved, please don't forget to set short name and make sure data consistency (Written by: Ahmed Basha)
        mainInbox.MergeNameChanges(
            ConsumptiveModification.NameAr,
            ConsumptiveModification.NameEn,
            mainInbox.ShortName
        );
        if (ConsumptiveModification.IsPlaceChanged)
        {
            ConsumptiveModification.Consumptive.MergePlaceChanges(ConsumptiveModification);
            mainInbox.MergePlaceChanges(
                ConsumptiveModification.CityObject,
                ConsumptiveModification.Location,
                ConsumptiveModification.RegionObject
            );
        }

        if (ConsumptiveModification.IsDateChanged)
        {
            ConsumptiveModification.Consumptive.MergeDateChanges(ConsumptiveModification);
            mainInbox.MergeDateChanges(
                ConsumptiveModification.IssueDateGregorian,
                ConsumptiveModification.DueDateGregorian,
                ConsumptiveModification.TimeFrom,
                ConsumptiveModification.TimeTo,
                ConsumptiveModification.IssueDateHijri,
                ConsumptiveModification.DueDateHijri
            );

            consumptiveDatesRepository.RemoveRange(ConsumptiveModification.Consumptive.ConsumptiveDates);
            ConsumptiveModification.Consumptive.ConsumptiveDates = mapper.Map<IList<ConsumptiveDates>>(
                ConsumptiveModification.ConsumptiveDates
            );
            ConsumptiveModification.Consumptive.ConsumptiveDates.ToList().ForEach(h => h.Id = 0);
        }

        var model = new WorkshopModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Consumptive,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.ConsumptiveModificationRequestApprovedEvent,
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
