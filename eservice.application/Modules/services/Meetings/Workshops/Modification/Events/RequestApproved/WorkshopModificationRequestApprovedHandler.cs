using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using services.Templates.License;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;

internal sealed class WorkshopModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IWorkshopModificationRepository workshopModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    ILicenseService licenseService
) : INotificationHandler<WorkshopModificationRequestApprovedEvent>
{
    public async Task Handle(WorkshopModificationRequestApprovedEvent notification, CancellationToken cancellationToken)
    {
        var workshopModification = await workshopModificationRepository.GetByRequestNumberForMergeChangesAsync(
            notification.RequestNumber,
            cancellationToken
        );

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == workshopModification.Workshop.RequestNumber,
            cancellationToken
        );

        workshopModification.Workshop.MergeNameChanges(workshopModification);
        mainInbox.MergeNameChanges(
            workshopModification.NameAr,
            workshopModification.NameEn,
            workshopModification.ShortName
        );
        if (workshopModification.IsPlaceChanged)
        {
            workshopModification.Workshop.MergePlaceChanges(workshopModification);
            mainInbox.MergePlaceChanges(
                workshopModification.City,
                workshopModification.Location,
                workshopModification.Region
            );
        }

        if (workshopModification.IsDateChanged)
        {
            workshopModification.Workshop.MergeDateChanges(workshopModification);
            mainInbox.MergeDateChanges(
                workshopModification.IssueDateGregorian.Value,
                workshopModification.DueDateGregorian.Value,
                workshopModification.IssueAppointment.Value,
                workshopModification.DueAppointment.Value,
                workshopModification.IssueDateHijri,
                workshopModification.DueDateHijri
            );
        }
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var todaySaudiDate = GlobalFunction.GetSaudiDateToday();

        var licenseFileIdAr = await licenseService.GenerateAsync(
            (ServiceType)mainInbox.FKServiceId,
            mainInbox.RequestNumber,
            mainInbox.LicenceNumber.ToString(),
            todaySaudiDate,
            TemplateLanguage.Ar
        );
        var licenseFileIdEn = await licenseService.GenerateAsync(
            (ServiceType)mainInbox.FKServiceId,
            mainInbox.RequestNumber,
            mainInbox.LicenceNumber.ToString(),
            todaySaudiDate,
            TemplateLanguage.En
        );

        var model = new WorkshopModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Workshop,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.WorkshopModificationRequestApprovedEvent,
            RequestNumber = modificationInbox.RequestNumber,
            FkApplicantUserId = notification.ApplicantUserId.ToLower(),
            FkCreationUserId = notification.ActorUserId.ToLower(),
            FkStatusId = modificationInbox.FKStatusId,
            ApplicationNumber = modificationInbox.ApplicationNumber,
            CreationUserRole = notification.Role,
            FKServiceId = modificationInbox.FKServiceId,
            FkProcessId = modificationInbox.ProcessId,
            RoleNameEn = role?.RoleName ?? string.Empty,
            RoleNameAr = role?.RoleNameAr ?? string.Empty,
            LicenseDocId = licenseFileIdAr,
            LicenseDocIdEn = licenseFileIdEn,
        };
        if (licenseFileIdAr is not null && licenseFileIdEn is not null)
        {
            mainInbox.LicenseDocId = licenseFileIdAr;
            mainInbox.LicenseDocIdEn = licenseFileIdEn;
            mainInbox.LicenseIssueDate = todaySaudiDate;
            applicationInboxRequestRepository.Update(mainInbox);
        }
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
