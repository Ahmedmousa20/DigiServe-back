using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Templates.License;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.Modification.Events.RequestApproved;

internal sealed class GatheringModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IInternshipModificationRepository internshipModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IRoleRepository roleRepository,
    IGatheringModificationRepository gatheringModificationRepository,
    ILicenseService licenseService
) : INotificationHandler<GatheringModificationRequestApprovedEvent>
{
    public async Task Handle(
        GatheringModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var gatheringModification = await gatheringModificationRepository.GetByRequestNumberForMergeChangesAsync(
            notification.RequestNumber,
            cancellationToken
        );

        var internshipmodificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == gatheringModification.Gathering.RequestNumber,
            cancellationToken
        );

        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);
        gatheringModification.Gathering.MergeNameChanges(gatheringModification);
        mainInbox.MergeNameChanges(gatheringModification.NameAr, gatheringModification.NameEn, mainInbox.ShortName);
        if (gatheringModification.IsPlaceChanged)
        {
            gatheringModification.Gathering.MergePlaceChanges(gatheringModification);
            mainInbox.MergePlaceChanges(
                gatheringModification.City,
                gatheringModification.Location,
                gatheringModification.Region
            );
        }

        if (gatheringModification.IsDateChanged)
        {
            gatheringModification.Gathering.MergeDateChanges(gatheringModification);
            mainInbox.MergeDateChanges(
                gatheringModification.IssueDateGregorian.Value,
                gatheringModification.DueDateGregorian.Value,
                gatheringModification.IssueAppointment.Value,
                gatheringModification.DueAppointment.Value,
                gatheringModification.IssueDateHijri,
                gatheringModification.DueDateHijri
            );
        }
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

        var model = new InternshipModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Gathering,
            FkStatusId = internshipmodificationInbox.FKStatusId,
            RequestNumber = internshipmodificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.GatheringModificationRequestApprovedEvent,
            RequestNumber = internshipmodificationInbox.RequestNumber,
            FkApplicantUserId = notification.ApplicantUserId.ToLower(),
            FkCreationUserId = notification.ActorUserId.ToLower(),
            FkStatusId = internshipmodificationInbox.FKStatusId,
            ApplicationNumber = internshipmodificationInbox.ApplicationNumber,
            CreationUserRole = notification.Role,
            FKServiceId = internshipmodificationInbox.FKServiceId,
            FkProcessId = internshipmodificationInbox.ProcessId,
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
